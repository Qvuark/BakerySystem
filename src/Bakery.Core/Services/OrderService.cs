using Bakery.Core.DTOs.Orders;
using Bakery.Core.DTOs;
using Bakery.Core.Entities;
using Bakery.Core.Exceptions;
using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Core.Enums;


namespace Bakery.Core.Services;

public class OrderService : IOrderService
{
    // The zone was renamed in 2022: new systems (Ubuntu 24.04) know only "Europe/Kyiv", old ones only "Europe/Kiev".
    private static readonly TimeZoneInfo KyivTimeZone =
        TimeZoneInfo.TryFindSystemTimeZoneById("Europe/Kyiv", out var kyiv)
            ? kyiv
            : TimeZoneInfo.FindSystemTimeZoneById("Europe/Kiev");

    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IPromoCodeRepository _promoCodeRepository;
    private readonly IInventoryAuditLogRepository _inventoryAuditLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInventoryService _inventoryService;
    private readonly IPromoCodeService _promoCodeService;
    private readonly IOrderNotificationService _notificationService;
    private readonly TimeProvider _timeProvider;

    public OrderService(
        IInventoryService inventoryService,
        IPromoCodeService promoCodeService,
        IOrderRepository orderRepository,
        IPromoCodeRepository promoCodeRepository,
        IProductRepository productRepository,
        IInventoryAuditLogRepository inventoryAuditLogRepository,
        IUnitOfWork unitOfWork,
        IOrderNotificationService notificationService,
        TimeProvider timeProvider
    )
    {
        _inventoryService = inventoryService;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _promoCodeRepository = promoCodeRepository;
        _inventoryAuditLogRepository = inventoryAuditLogRepository;
        _unitOfWork = unitOfWork;
        _promoCodeService = promoCodeService;
        _notificationService = notificationService;
        _timeProvider = timeProvider;
    }
    private void ValidateRequest(PlaceOrderRequest request)
    {
        if (!request.Items.Any())
            throw new OrderEmptyException();
        if (request.Items.Count > 20)
            throw new OrderTooLargeException(request.Items.Count.ToString());
        if (request.Items.Any(i => i.Quantity <= 0))
            throw new InvalidQuantityException("Order contains invalid quantity.");
    }

    private void ValidateBusinessHours()
    {
        var now = TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), KyivTimeZone);
        bool isWorkday = now.DayOfWeek is >= DayOfWeek.Monday and <= DayOfWeek.Saturday;
        bool isWorkHour = now.TimeOfDay >= new TimeSpan(8, 0, 0) && now.TimeOfDay < new TimeSpan(20, 30, 0);
        if (!isWorkday || !isWorkHour)
            throw new BadRequestException("Orders accepted Mon–Sat, 08:00–20:30 Kyiv time.");
    }
    private async Task<List<Product>> LoadAndValidateProductsAsync(PlaceOrderRequest request, CancellationToken ct)
    {
        var products = await _productRepository.GetWithRecipesByIdsAsync(request.Items.Select(i=>i.ProductId), ct);
        foreach (var item in request.Items)
            if (products.All(p => p.Id != item.ProductId))
                throw new NotFoundException($"Product {item.ProductId} not found");
        if(products.Any(p=>!p.IsAvailable || p.IsArchived))
            throw new ProductUnavailableException("One or more products are not available or archived.");
        return products;
    }
    private async Task<PromoCode?> GetPromoCodeAsync(string? code, CancellationToken ct)
    {
        if(string.IsNullOrWhiteSpace(code))
            return null;
        var result = await _promoCodeService.ValidateAsync(code,ct);
        if(!result.IsValid)
            throw new PromoCodeException(result.ErrorCode!);
        return await _promoCodeRepository.GetByCodeAsync(code, ct);
    }
    private Dictionary<Guid, decimal> CalculateRequiredIngredients(PlaceOrderRequest request,List<Product> products)
    {
        var required = new Dictionary<Guid, decimal>();
        foreach(var item in request.Items)
        {
            var product = products.First(p=>p.Id==item.ProductId);
            foreach(var ingredient in product.ProductIngredients)
            {
                var needed = ingredient.Quantity * item.Quantity;
                if(required.ContainsKey(ingredient.IngredientId))
                    required[ingredient.IngredientId]+=needed;
                else
                    required[ingredient.IngredientId]=needed;
            }
        }
        return required;
    }
    private void CheckStock(Dictionary<Guid, decimal> required, List<Product> products)
    {
        var deficits = new List<InsufficientStockItem>();
        foreach(var (requiredId, neededQuantity) in required)
        {
            var ingredient = products.SelectMany(p=>p.ProductIngredients).First(pi=>pi.IngredientId==requiredId).Ingredient;
            if(ingredient.StockQuantity<neededQuantity)
                deficits.Add(new InsufficientStockItem(ingredient.Id, ingredient.Name, neededQuantity, ingredient.StockQuantity));
        }
        if(deficits.Any())
            throw new InsufficientStockException(deficits);
    }
    private(decimal total, decimal discount, decimal final) CalculatePricing(PlaceOrderRequest request, 
        List<Product> products, PromoCode? promo)
    {
        decimal total = 0m;
        decimal discount = 0m;
        foreach(var item in request.Items)
            total+=products.First(p=>p.Id==item.ProductId).Price * item.Quantity;
        if(promo is not null)
            discount = total * promo.DiscountPercent/100m;
        return (total,discount,total-discount);
    }
    private DateTimeOffset CalculateEstimatedReady(List<Product> products)=> DateTimeOffset.UtcNow + TimeSpan.FromMinutes(products.Max(p => p.PrepTimeMinutes));
    private List<InventoryAuditLog> AdjustStock(IEnumerable<OrderItem> items,
        decimal direction, AuditOperation operation, Guid orderId)
    {
        var logs = new List<InventoryAuditLog>();
        foreach (var item in items)
        {
            foreach (var pi in item.Product.ProductIngredients)
            {
                var delta = pi.Quantity * item.Quantity * direction;
                var before = pi.Ingredient.StockQuantity;
                pi.Ingredient.StockQuantity += delta;
                var after = pi.Ingredient.StockQuantity;
                logs.Add(new InventoryAuditLog
                {
                    Id = Guid.NewGuid(),
                    IngredientId = pi.IngredientId,
                    Operation = operation,
                    QuantityDelta = delta,
                    StockBefore = before,
                    StockAfter = after,
                    OrderId = orderId,
                    CreatedAt = DateTimeOffset.UtcNow
                });
            }
        }
        return logs;
    }
    private async Task<Order> PersistOrderAsync(
        PlaceOrderRequest request,
        List<Product> products,
        PromoCode? promo,
        decimal total,
        decimal discount,
        decimal final,
        DateTimeOffset estimatedReady,
        CancellationToken ct
    )
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(ct);
            var order = new Order
            {
                Id=Guid.NewGuid(),
                Status = OrderStatus.New,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                TotalPrice = total,
                DiscountAmount = discount,
                FinalPrice = final,
                EstimatedReadyAt = estimatedReady,
                CustomerName = request.CustomerName,
                CustomerPhone = request.CustomerPhone,
                CustomerEmail = request.CustomerEmail,
                PromoCode = promo
            };
            order.Items = request.Items.Select(item => new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                PriceAtOrder = products.First(p=>p.Id==item.ProductId).Price,
                Product = products.First(p=>p.Id==item.ProductId)
            }).ToList();
            await _orderRepository.AddAsync(order,ct);
            var logs = AdjustStock(order.Items, -1m, AuditOperation.WriteOff, order.Id);
            await _inventoryAuditLogRepository.AddRangeAsync(logs,ct);
            await _inventoryService.RecalculateAvailabilityAsync(products.SelectMany(p=>p.ProductIngredients).Select(pi=>pi.IngredientId),ct);
            if(promo is not null)
                promo.CurrentUses++;
            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitAsync(ct);
            return order;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }
    private OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            CustomerEmail = order.CustomerEmail,
            Status = order.Status.ToString(),
            TotalPrice = order.TotalPrice,
            DiscountAmount = order.DiscountAmount,
            FinalPrice = order.FinalPrice,
            EstimatedReadyAt = order.EstimatedReadyAt,
            CreatedAt = order.CreatedAt,
            PromoCode = order.PromoCode?.Code,
            Items = order.Items.Select(item => new OrderItemResponse
            {
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                PriceAtOrder = item.PriceAtOrder
            }).ToList()
        };
    }
    public async Task<OrderResponse> PlaceOrderAsync(PlaceOrderRequest request, CancellationToken ct = default)
    {
        ValidateRequest(request);
        ValidateBusinessHours();
        var products = await LoadAndValidateProductsAsync(request, ct);
        var required = CalculateRequiredIngredients(request, products);
        CheckStock(required, products);
        var promo = await GetPromoCodeAsync(request.PromoCode,ct);
        var (total, discount, final) = CalculatePricing(request, products, promo);
        var estimatedReady = CalculateEstimatedReady(products);
        var order = await PersistOrderAsync(request, products, promo, total, discount, final, estimatedReady, ct);
        await _notificationService.NotifyOrderCreatedAsync(order, ct);
        return MapToResponse(order);
    }
    public async Task<PagedResult<OrderResponse>> GetOrdersAsync(OrderFilter filter, CancellationToken ct = default)
    {
        var paged = await _orderRepository.GetFilteredAsync(filter,ct);
        var items = paged.Items.Select(MapToResponse).ToList();
        return new PagedResult<OrderResponse>(paged.Total, paged.Page, paged.PageSize, items);
    }
    public async Task<OrderResponse> GetOrderByIdAsync(Guid id, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(id,ct);
        if(order is null)
            throw new NotFoundException($"Order {id} not found");
        return MapToResponse(order);
    }
    public async Task<OrderResponse> ChangeStatusAsync(Guid id, ChangeStatusRequest request, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(id, ct);
        if (order is null) 
            throw new NotFoundException($"Order {id} not found");
        if (!Enum.TryParse<OrderStatus>(request.NewStatus, true, out var newStatus))
            throw new BadRequestException($"Invalid status: {request.NewStatus}");
        var allowedTransitions = new Dictionary<OrderStatus, HashSet<OrderStatus>>
        {
            [OrderStatus.New] = [OrderStatus.InProgress],
            [OrderStatus.InProgress] = [OrderStatus.Ready],
        };
        if (!allowedTransitions.TryGetValue(order.Status, out var allowed) || !allowed.Contains(newStatus))
            throw new InvalidStatusTransitionException(order.Status,newStatus);
        var oldStatus = order.Status;
        order.Status = newStatus;
        order.UpdatedAt = DateTimeOffset.UtcNow;
        await _unitOfWork.SaveChangesAsync(ct);
        await _notificationService.NotifyOrderStatusChangedAsync(id, oldStatus, newStatus, ct);
        return MapToResponse(order);
    }
    public async Task<OrderResponse> CancelOrderAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetByIdWithEverythingAsync(id, ct);
        if (order is null) 
            throw new NotFoundException($"Order {id} not found");
        if (order.Status != OrderStatus.New)
            throw new CancelNotAllowedException($"Order {id} cannot be cancelled, status: {order.Status}");
        
        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTimeOffset.UtcNow;
            var logs = AdjustStock(order.Items, 1m, AuditOperation.Return, order.Id);
            await _inventoryAuditLogRepository.AddRangeAsync(logs, ct);
            await _inventoryService.RecalculateAvailabilityAsync(order.Items.SelectMany(i =>                              
                i.Product.ProductIngredients).Select(pi =>pi.IngredientId),ct);
            if(order.PromoCode is not null)
                order.PromoCode.CurrentUses--;
            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitAsync(ct);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
        await _notificationService.NotifyOrderStatusChangedAsync(id, OrderStatus.New, OrderStatus.Cancelled, ct);
        return MapToResponse(order);
    }
    public async Task AutoCancelAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetByIdWithEverythingAsync(id, ct);
        if(order is null || order.Status != OrderStatus.New)
            return;
        try
        {
            await _unitOfWork.BeginTransactionAsync(ct);
            order.Status = OrderStatus.AutoCancelled;
            order.UpdatedAt = DateTimeOffset.UtcNow;
            var logs = AdjustStock(order.Items, 1m, AuditOperation.Return, order.Id);
            await _inventoryAuditLogRepository.AddRangeAsync(logs, ct);
            await _inventoryService.RecalculateAvailabilityAsync(order.Items.SelectMany(i =>
            i.Product.ProductIngredients).Select(pi => pi.IngredientId), ct);
            if(order.PromoCode is not null)
                order.PromoCode.CurrentUses--;
            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitAsync(ct);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
        await _notificationService.NotifyOrderStatusChangedAsync(id, OrderStatus.New, OrderStatus.AutoCancelled, ct);
    }
    
}