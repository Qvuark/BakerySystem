# 🥖 BakerySystem — Повний контекст для наступної сесії

> Файл для копіювання в контекст нового чату з Claude / Anti-gravity.
> Всередину всі документи, не лізь в Obsidian.

---

## BakerySystem — Context

### Документація

Vault: `/Users/dev/DEV/brain/bakery_vault/`

### Стек

ASP.NET Core 8 · EF Core 8 · PostgreSQL 16 · SignalR · xUnit · Docker Compose

### Структура проекту

```
/Users/dev/DEV/Projects/BakerySystem/
├── BakerySystem.sln
├── src/
│   ├── Bakery.Api/            — контролери, middleware, Program.cs
│   ├── Bakery.Core/           — entities, interfaces, services, DTOs, exceptions
│   └── Bakery.Infrastructure/ — EF Core, репозиторії, SignalR hub, background job
└── tests/
    └── Bakery.Tests/        — xUnit, Moq, FluentAssertions
```

### Правила — не порушувати

- `decimal` для всіх грошей і кількостей. Ніколи float/double
- `Guid` для всіх PK, генерується в C# до збереження
- Async/await скрізь, `CancellationToken ct = default` в кожному методі
- `Bakery.Core` — нульові зовнішні залежності (ні EF Core, ні SignalR)
- Бізнес-логіка тільки в сервісах. Контролери — тонкі, без try/catch
- Транзакції через `IUnitOfWork` в сервісах
- Виключення кидаються з сервісів → `ExceptionHandlingMiddleware` → HTTP
- Комітити після кожного checkpoint — кодова база завжди зелена

### Поточний статус

Хай юзер оновить при старті:

- [ ] Phase 0 — Scaffolding + Docker
- [ ] Phase 1 — Entities + перша міграція
- [ ] Phase 2 — Shared infrastructure
- [ ] Phase 3 — Catalog CRUD
- [ ] Phase 4 — PlaceOrder (ядро)
- [ ] Phase 5 — Order management
- [ ] Phase 6 — Inventory
- [ ] Phase 7 — Промокоди
- [ ] Phase 8 — SignalR
- [ ] Phase 9 — Background + Rate Limit + Serilog + Health
- [ ] Phase 10 — Тести
- [ ] Phase 11 — Frontend
- [ ] Phase 12 — Docker фінал + README

---

## 🎯 Execution Roadmap — 13 Фаз

### Глобальні правила

- **Комітити після кожного checkpoint**
- **Не починати наступну фазу** поки чекліст поточної не зелений
- **Тести писати одразу** коли сервіс свіжий в голові
- **Міграції EF** — одна на логічну зміну
- **Swagger** — перевіряти ВІЗУАЛЬНО кожен ендпоінт
- Якщо застряг > 30 хв — неправильно декомпозував

---

## Phase 0 — Scaffolding + Docker (2 год)

**Ціль:** solution, PostgreSQL у Docker, API стартує, Swagger, health endpoint.

### Кроки

1. Таблиця структури: `BakerySystem/src/` + `tests/`
2. Scaffolding:
   ```bash
   dotnet new sln -n BakerySystem
   dotnet new webapi -n Bakery.Api -o src/Bakery.Api
   dotnet new classlib -n Bakery.Core -o src/Bakery.Core
   dotnet new classlib -n Bakery.Infrastructure -o src/Bakery.Infrastructure
   dotnet new xunit -n Bakery.Tests -o tests/Bakery.Tests
   ```
3. References & NuGet
4. Видалити `WeatherForecast`
5. `docker-compose.yml` з PostgreSQL 16
6. `.env` + `.gitignore`
7. `appsettings.Development.json` — connection string
8. `docker compose up -d postgres`
9. `Bakery.Api/Program.cs` — Swagger + GET /health
10. `dotnet run --project src/Bakery.Api`

### Checkpoint

- [ ] `dotnet build` без warnings
- [ ] PostgreSQL у Docker
- [ ] http://localhost:5000/swagger відкривається
- [ ] http://localhost:5000/health → 200

### Commit
```
Phase 0: Scaffolding + Docker Compose + Postgres
```

### Ловушки
- Порти: якщо 5432 зайнятий → `5433:5432`
- `dotnet tool install --global dotnet-ef` якщо потрібен

---

## Phase 1 — Entities + Міграція (2-3 год)

**Ціль:** Всі таблиці в БД, seed-дані.

### Enums в `Bakery.Core/Enums/`
- `OrderStatus.cs` — New, InProgress, Ready, Cancelled, AutoCancelled
- `AuditOperation.cs` — WriteOff, Supply, Return

### Entities в `Bakery.Core/Entities/` (по порядку)
1. Ingredient
2. Product
3. ProductIngredient (composite key)
4. PromoCode
5. Order
6. OrderItem
7. InventoryAuditLog

Правила:
- Гроші: `decimal`
- Кількості: `decimal`
- PK: `Guid`
- Timestamps: `DateTime.UtcNow`
- Навігаційні властивості: ініціалізувати колекції

### Конфігурації в `Infrastructure/Persistence/Configurations/`
- Separate `IEntityTypeConfiguration<T>` на кожну entity
- `HasCheckConstraint`, `HasIndex`, `HasConversion<string>()` для enum
- `HasPrecision` для decimal типів
- Composite key: `HasKey(pi => new { pi.ProductId, pi.IngredientId })`

### AppDbContext
- Всі DbSet
- `OnModelCreating` → `ApplyConfigurationsFromAssembly`

### DependencyInjection.cs (каркас)
```csharp
public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
{
    services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));
    return services;
}
```

### Міграція
```bash
dotnet ef migrations add InitialCreate --project src/Bakery.Infrastructure --startup-project src/Bakery.Api
dotnet ef database update
```

### Seed в `DbSeeder.cs`
- 3-4 інгредієнти (борошно, масло, цукор, дріжджі)
- 2-3 продукти (круасан, булочка, багет)
- Рецептури
- 1 промокод SAVE10

Викликати з `Program.cs` в Development.

### Checkpoint

- [ ] `\dt` у psql показує 7 таблиць
- [ ] `SELECT * FROM products` повертає seed
- [ ] Міграція детермінізм: remove + add = той самий результат

### Commit
```
Phase 1: Entities, configurations, initial migration, seed
```

### Ловушки
- Npgsql 6.0+ потребує UTC: `Kind = DateTimeKind.Utc`
- Enum як string: `HasConversion<string>()`
- Cascade delete: для `orders.promo_code_id` → `OnDelete(DeleteBehavior.Restrict)`

---

## Phase 2 — Shared Infrastructure (2 год)

**Ціль:** exceptions, IUnitOfWork, middleware.

### Exceptions в `Bakery.Core/Exceptions/`
- DomainException (base)
- NotFoundException
- DuplicateException
- InsufficientStockException (з Details: List<StockDeficit>)
- ProductUnavailableException
- OrderEmptyException, OrderTooLargeException, InvalidQuantityException
- PromoCodeException (з Code)
- InvalidStatusTransitionException
- CancelNotAllowedException

### IUnitOfWork в Core
```csharp
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);
}
```

Реалізація в Infrastructure (окремий клас або сам DbContext).

### ExceptionHandlingMiddleware в `Api/Middleware/`
- Catch-all на всі exceptions
- Маппінг: Exception Type → (HTTP Status, Code)
- `InsufficientStockException` → 400 + Details
- Unknown → 500 + INTERNAL_ERROR
- Формат: `{ code, message, details? }`

### Program.cs
```csharp
builder.Services.AddInfrastructure(config);
app.UseMiddleware<ExceptionHandlingMiddleware>(); // ПЕРШИМ!
```

### Swagger
- XML-коментарі: `<GenerateDocumentationFile>true`
- Title, Version
- Error response examples

### Checkpoint

- [ ] `throw new NotFoundException("test")` → 404
- [ ] `throw new Exception("oops")` → 500 + INTERNAL_ERROR
- [ ] Swagger UI показує metadata

### Commit
```
Phase 2: Shared infrastructure - IUnitOfWork, exceptions, middleware
```

---

## Phase 3 — Catalog CRUD (3-4 год)

**Ціль:** Products, Ingredients, Recipes, Cost, Low-stock.

Вертикальний слайс: контролер → сервіс → репо → EF. Встановити патерн.

### 3.1 Products CRUD

**Порядок:**
1. DTOs: ProductResponse, CreateProductRequest, UpdateProductRequest, ProductCostResponse
2. IProductRepository interface
3. ProductRepository impl
4. ProductService
5. ProductsController
6. DI registration

**Ендпоінти:**
- GET /products (фільтр: archived=false, ?isAvailable=true|false)
- POST /products → 201
- PUT /products/{id}
- DELETE /products/{id} (soft: is_archived=true)

**Валідація:** price > 0, prepTime > 0.

**Checkpoint:** Всі CRUD через Swagger, soft delete не показує в GET.

**Commit:** `Phase 3.1: Products CRUD`

### 3.2 Ingredients CRUD

По тій самій схемі.

**Специфіка:**
- Унікальність name → DuplicateException
- PUT не міняє stockQuantity (тільки через /inventory/supply)
- DELETE перевіряє що не в рецептурах → DuplicateException(INGREDIENT_IN_USE)

**Commit:** `Phase 3.2: Ingredients CRUD`

### 3.3 Recipes (product_ingredients)

**Ендпоінти:**
- GET /products/{id}/ingredients
- POST /products/{id}/ingredients (upsert)
- DELETE /products/{id}/ingredients/{ingredientId}

Логіка в ProductService.

**Commit:** `Phase 3.3: Recipes management`

### 3.4 Cost Calculation

GET /products/{id}/cost — собівартість по рецептурі.

Алгоритм:
1. Load product + recipe + ingredients
2. Для кожного: totalCost = quantity × pricePerUnit
3. Сумувати + return ProductCostResponse

**Commit:** `Phase 3.4: Product cost calculation`

### 3.5 Low-stock

GET /inventory/low-stock → WHERE stock_quantity < min_stock.

Створити InventoryController.

**Commit:** `Phase 3.5: Low-stock endpoint`

### Checkpoint Phase 3

- [ ] Всі CRUD ендпоінти каталогу через Swagger
- [ ] Soft delete не показує архівовані
- [ ] Cost calculation правильна
- [ ] Low-stock показує нижче мінімуму

---

## Phase 4 — PlaceOrder ⭐ (4-5 год)

**ГОЛОВНА БІЗНЕС-ТРАНЗАКЦІЯ.**

### DTOs

`Core/DTOs/Orders/`:
- PlaceOrderRequest (customerName, phone, promoCode?, items[])
- OrderItemRequest (productId, quantity)
- OrderResponse (all + items + estimatedReadyAt)
- OrderItemResponse (productId, name, quantity, priceAtOrder)
- StockDeficitDto (for exception.Details)

### Repositories

**IProductRepository** → додати:
```csharp
Task<List<Product>> GetWithRecipesByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct);
```

**IOrderRepository** (новий):
- AddAsync(Order order, ct)
- GetByIdWithItemsAsync(Guid id, ct)

**IInventoryAuditLogRepository** (новий):
- AddRangeAsync(IEnumerable<InventoryAuditLog> logs, ct)

**IPromoCodeRepository** (новий):
- GetByCodeAsync(string code, ct) — case-insensitive

### OrderService.PlaceOrderAsync — алгоритм

```
1. ValidateRequest — не порожній, ≤10 позицій, qty≥1
2. LoadAndValidateProducts — exist, !archived, isAvailable=true
3. ValidatePromoCode — exist, active, in dates, not exhausted
4. CalculateRequiredIngredients — агрегувати по ingredientId
5. CheckStock — перевірити ВСІ, зібрати список нестачі
6. CalculatePricing — totalPrice, discountAmount, finalPrice
7. CalculateEstimatedReady — createdAt + MAX(prepTimeMinutes)
8. PersistOrderAsync (ТРАНЗАКЦІЯ) — створити order + items + списати stock + audit log + promo++
9. NotifyOrderCreatedAsync (поза транзакцією) — SignalR
```

### Транзакція (крок 8)

```
BEGIN TRANSACTION
  a. CREATE order + INSERT order_items
  b. UPDATE ingredients stockQuantity -= qty
  c. INSERT inventory_audit_log WriteOff
  d. promo.CurrentUses++ (якщо є)
  e. RecalculateIsAvailable
COMMIT
```

**КРИТИЧНО:**
- Крок 5: перевіряє ВСІ інгредієнти, зібрати повний список, потім кидати exception
- Крок 8: все в одній транзакції
- Крок 9: ТІЛЬКИ після commit. Якщо SignalR впаде — замовлення вже збережене

### NotificationService (заглушка на цю фазу)

```csharp
public class NullOrderNotificationService : IOrderNotificationService
{
    public Task NotifyOrderCreatedAsync(Order order) 
    { 
        _logger.LogInformation("Order created: {Id}", order.Id); 
        return Task.CompletedTask; 
    }
}
```

В Phase 8 заміниться на SignalR.

### Controller

```csharp
[HttpPost]
public async Task<IActionResult> PlaceOrder(PlaceOrderRequest request, CancellationToken ct)
{
    var result = await _orderService.PlaceOrderAsync(request, ct);
    return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
}
```

### Тести — ОДРАЗУ

- ✅ Happy path: 1 product, 2 qty
- ✅ Happy path: 2 products з спільним ingredient (перевірити агрегацію)
- ✅ Happy path з промокодом
- ❌ Нестача одного ingredient → exception, БД не змінилась
- ❌ Нестача двох ingredients → exception.Details містить ОБА

### Checkpoint

- [ ] POST /orders → 201
- [ ] В БД: order + items, stock зменшився, audit log WriteOff
- [ ] POST /orders з нестачею → 400 INSUFFICIENT_STOCK, БД не змінилась
- [ ] 4+ тести зелені

### Commit
```
Phase 4: PlaceOrder core logic with atomic transaction
```

### Ловушки
- Дублікати productId: злити quantity
- Race condition: в одній транзакції Postgres READ COMMITTED це не гарантовано (v1.1: optimistic locking)
- Decimal: `Math.Round(..., 2, AwayFromZero)`
- UTC: `DateTime.UtcNow` СКРІЗЬ

---

## Phase 5 — Order Management (2 год)

**Ціль:** GET, PATCH status, POST cancel.

### GET /orders + GET /orders/{id}

**IOrderRepository** → додати:
- GetFilteredAsync(OrderFilter filter, ct)
- OrderFilter: Status?, Phone?, From?, To?, Page, PageSize

Sorting: `ORDER BY created_at DESC`
Пагінація: `{ total, page, pageSize, items }`

### PATCH /orders/{id}/status

`OrderService.ChangeStatusAsync(orderId, newStatus, ct)`:

Дозволені переходи:
- New → InProgress
- InProgress → Ready

Інші → InvalidStatusTransitionException.

Після save: нотифікація OrderStatusChanged.

### POST /orders/{id}/cancel

Алгоритм:
1. Load order з items
2. Перевірити status == New (інакше CancelNotAllowedException)
3. Транзакція:
   - Status → Cancelled
   - Для кожного OrderItem: по рецептурі розрахувати qty
   - stockQuantity += qty
   - Audit log Return
   - promo.CurrentUses-- (якщо є)
   - RecalculateIsAvailable
4. Нотифікація

### Тести

- ✅ Cancel з New → Cancelled, stock повернуто
- ✅ Cancel з промокодом → currentUses--
- ❌ Cancel з InProgress → CancelNotAllowedException
- ✅ ChangeStatus New → InProgress → Ready
- ❌ ChangeStatus Ready → New → InvalidStatusTransitionException

### Checkpoint

- [ ] Замовлення створене → PATCH status → оновлено
- [ ] POST cancel → інгредієнти повернулись
- [ ] Тести зелені

### Commit
```
Phase 5: Order status transitions and cancellation with stock return
```

---

## Phase 6 — Inventory (2 год)

**Ціль:** supply, audit log.

### POST /inventory/supply

`InventoryService.SupplyAsync(SupplyRequest, ct)`:

1. Load ingredients (error якщо не exist)
2. Транзакція:
   - stock_before = stockQuantity
   - stockQuantity += qty
   - Audit log Supply
   - RecalculateIsAvailable
3. Return SupplyResponse з before/after

### GET /inventory/audit-log

Фільтри: ingredientId, orderId, operation, from, to.

`IInventoryAuditLogRepository` → GetFilteredAsync.

Sorting: `ORDER BY created_at DESC`.

### RecalculateIsAvailable (винести в InventoryService)

Окремий public метод `RecalculateAvailabilityAsync(ingredientIds, ct)`.

OrderService і InventoryService обидва викликають його.

### Checkpoint

- [ ] POST /inventory/supply → 200
- [ ] Продукт isAvailable false → після supply true
- [ ] GET /inventory/audit-log показує історію

### Commit
```
Phase 6: Inventory supply and audit log
```

---

## Phase 7 — Promo Codes (2 год)

**Ціль:** CRUD + validate + PlaceOrder integration.

### CRUD /promo-codes

Стандартний vertical slice.

**Specifics:**
- POST: unique code → DuplicateException(DUPLICATE_CODE)
- DELETE: check не використаний → DuplicateException(PROMO_IN_USE)

### POST /promo/validate

`PromoCodeService.ValidateAsync(string code, ct)`:
- **Не кидає exception**
- Return `PromoValidationResult { IsValid, DiscountPercent?, Code?, Message? }`

Алгоритм:
1. Exist & active?
2. In dates?
3. Not exhausted?

### PlaceOrder Integration

В Phase 4 є `ValidatePromoCodeAsync` в OrderService. Тепер:
- `/promo/validate` → return result (не exception)
- `PlaceOrder` → якщо невалідний → throw PromoCodeException

### Тести

- ✅ ValidateAsync: valid → IsValid=true
- ✅ ValidateAsync: expired → IsValid=false, PROMO_EXPIRED
- ✅ ValidateAsync: exhausted → IsValid=false, PROMO_MAX_USES
- ✅ PlaceOrder з SAVE10 → discount = 10%, currentUses++
- ✅ Cancel з промокодом → currentUses--

### Checkpoint

- [ ] POST /promo/validate SAVE10 → IsValid=true
- [ ] POST /promo/validate невідомий → IsValid=false
- [ ] POST /orders з промо → discount застосована

### Commit
```
Phase 7: Promo codes CRUD, validation, PlaceOrder integration
```

---

## Phase 8 — SignalR (1.5 год)

**Ціль:** замінити null-notification на реальний SignalR.

### OrderHub

`Infrastructure/Hubs/OrderHub.cs`:

```csharp
public class OrderHub : Hub { }
```

Опційно: метод `JoinDashboard()` → додати в групу "dashboard".

### SignalROrderNotificationService

`Infrastructure/Services/SignalROrderNotificationService.cs`:

```csharp
public class SignalROrderNotificationService : IOrderNotificationService
{
    private readonly IHubContext<OrderHub> _hub;
    
    public Task NotifyOrderCreatedAsync(Order order)
        => _hub.Clients.All.SendAsync("OrderCreated", MapToDto(order));
    
    public Task NotifyOrderStatusChangedAsync(Guid orderId, OrderStatus oldStatus, OrderStatus newStatus)
        => _hub.Clients.All.SendAsync("OrderStatusChanged", new { 
            orderId, 
            oldStatus = oldStatus.ToString(), 
            newStatus = newStatus.ToString(), 
            updatedAt = DateTime.UtcNow 
        });
}
```

### DI Registration

```csharp
builder.Services.AddSignalR();
builder.Services.AddScoped<IOrderNotificationService, SignalROrderNotificationService>();

app.MapHub<OrderHub>("/hubs/orders");
```

### Підключити everywhere

- PlaceOrderAsync → OrderCreated
- ChangeStatusAsync → OrderStatusChanged
- CancelOrderAsync → OrderStatusChanged (Cancelled)
- AutoCancellationService → OrderStatusChanged (AutoCancelled)

### Ручний Тест

```html
<script src="https://cdn.jsdelivr.net/npm/@microsoft/signalr@8.0.0/dist/browser/signalr.min.js"></script>
<script>
const conn = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/orders")
    .build();
conn.on("OrderCreated", (data) => console.log("NEW:", data));
conn.on("OrderStatusChanged", (data) => console.log("STATUS:", data));
await conn.start();
</script>
```

Відкрити в 1 вікні, в іншому: POST /orders → має прилетіти OrderCreated.

### Checkpoint

- [ ] Браузер отримує OrderCreated при POST
- [ ] Отримує OrderStatusChanged при PATCH status
- [ ] Отримує OrderStatusChanged при POST cancel

### Commit
```
Phase 8: SignalR real-time notifications
```

### Ловушки
- CORS: AddCors з AllowCredentials() (обов'язково для WebSocket)
- Serialization: enum як int по замовчуванню → JsonStringEnumConverter якщо хочеш рядки
- Nullable refs: завжди DTO, не entity

---

## Phase 9 — Background + Rate Limit + Serilog + Health (2-3 год)

### AutoCancellationService

`Infrastructure/BackgroundJobs/OrderAutoCancellationService.cs`:

```csharp
public class OrderAutoCancellationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrderAutoCancellationService> _logger;
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try { await RunOnceAsync(stoppingToken); }
            catch (Exception ex) { _logger.LogError(ex, "AutoCancellation tick failed"); }
        }
    }
    
    private async Task RunOnceAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var orderRepo = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
        var orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
        
        var threshold = DateTime.UtcNow.AddMinutes(-30);
        var stale = await orderRepo.GetStaleNewOrdersAsync(threshold, ct);
        
        foreach (var order in stale)
        {
            try { await orderService.AutoCancelAsync(order.Id, ct); }
            catch (Exception ex) { _logger.LogWarning(ex, "Failed to auto-cancel order {OrderId}", order.Id); }
        }
    }
}
```

**OrderService.AutoCancelAsync:**
- Не перевіряє дозволеність
- Status → AutoCancelled
- audit_log.note = "AutoCancelled by system after 30 min"

Registration: `builder.Services.AddHostedService<OrderAutoCancellationService>();`

**Тест:** psql: `UPDATE orders SET created_at = now() - interval '35 minutes' WHERE status = 'New'` → через 1 хв → AutoCancelled + stock повернуто.

### Rate Limiting

IP-based (для MVP простіше):

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("per-ip", context =>
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetSlidingWindowLimiter(ip, _ => new()
        {
            PermitLimit = 5, 
            Window = TimeSpan.FromMinutes(1), 
            SegmentsPerWindow = 6
        });
    });
    options.RejectionStatusCode = 429;
});
app.UseRateLimiter();
```

На контролері:
```csharp
[EnableRateLimiting("per-ip")]
public async Task<IActionResult> PlaceOrder(...) { }
```

### Serilog

```csharp
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());
```

Key logs:
- PlaceOrder OK → Info
- InsufficientStock → Warning
- Unknown exception → Error
- AutoCancellation → Warning

### Health Checks

```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

app.MapHealthChecks("/health", new()
{
    ResponseWriter = async (ctx, report) =>
    {
        ctx.Response.ContentType = "application/json";
        await ctx.Response.WriteAsJsonAsync(new {
            status = report.Status.ToString(),
            database = report.Entries.GetValueOrDefault("database").Status.ToString()
        });
    }
});
```

### Checkpoint Phase 9

- [ ] Замовлення 35 хв тому → через 1 хв AutoCancelled
- [ ] 6-та спроба POST за хвилину → 429
- [ ] Логи в консолі structured
- [ ] GET /health → 200 JSON, якщо Postgres впав → 503

### Commit
```
Phase 9: Background auto-cancellation, rate limiting, logging, health checks
```

---

## Phase 10 — Тести Фінал (2 год)

**Ціль:** закрити всі тест-кейси.

### Структура

```
Bakery.Tests/
├── Services/
│   ├── OrderServiceTests.cs
│   ├── InventoryServiceTests.cs
│   ├── PromoCodeServiceTests.cs
│   └── AutoCancellationServiceTests.cs
├── Helpers/
│   └── TestDataBuilder.cs
```

### Стратегія

- OrderService, InventoryService, PromoCodeService → Moq repos + IUnitOfWork
- AutoCancellationService → то ж + мок IServiceScopeFactory
- Не тестувати: контролери, репо, middleware

### Чекліст тестів

**OrderService.PlaceOrder:**
- [ ] Happy path
- [ ] Happy path з промо
- [ ] Нестача 1 ingredient
- [ ] Нестача 2+ ingredients → details містить ВСІ
- [ ] PRODUCT_UNAVAILABLE
- [ ] ORDER_EMPTY, TOO_LARGE
- [ ] PROMO_EXPIRED, MAX_USES
- [ ] Exception → SignalR НЕ викликаний

**OrderService.CancelOrder:**
- [ ] Success + stock return
- [ ] З промо → currentUses--
- [ ] InProgress → CancelNotAllowedException
- [ ] NOT_FOUND

**OrderService.ChangeStatus:**
- [ ] New → InProgress ✅
- [ ] InProgress → Ready ✅
- [ ] Ready → New ❌

**InventoryService.Supply:**
- [ ] 1 ingredient
- [ ] isAvailable перераховується

**RecalculateIsAvailable:**
- [ ] Becomes unavailable
- [ ] Becomes available
- [ ] Multiple ingredients: all must be sufficient

**AutoCancellation:**
- [ ] Cancels stale (35 min)
- [ ] Doesn't touch fresh (10 min)
- [ ] Doesn't touch InProgress
- [ ] Continues after exception

### Commit
```
Phase 10: Complete test coverage for business logic
```

---

## Phase 11 — Frontend (3-4 год)

**Ціль:** 2 сторінки + SignalR.

### Сторінка 1: `/` (Client)
- Grid продуктів (GET /products, isAvailable=true)
- Клік → добавляє в кошик (state)
- Кошик збоку: список, сума
- Форма: ім'я, телефон, промокод (btn "Застосувати" → POST /promo/validate)
- Кнопка "Оформити" → POST /orders
- Success: модалка з підтвердженням + estimatedReadyAt
- Error: toast з error message

### Сторінка 2: `/dashboard` (Staff)
- Список активних замовлень (status in [New, InProgress])
- Картка: ім'я, phone, items, сума, статус, кнопки переходу
- SignalR: нові замовлення додаються без F5
- OrderStatusChanged: update картка

### SignalR Integration
```js
const conn = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/orders")
    .build();
conn.on("OrderCreated", (order) => setOrders(prev => [order, ...prev]));
conn.on("OrderStatusChanged", ({orderId, newStatus}) => {
    setOrders(prev => prev.map(o => o.id === orderId ? {...o, status: newStatus} : o));
});
```

### Stack рекомендований
- Vite + React 18
- Tailwind або built-in CSS
- No redux, useState + fetch

### Checkpoint

- [ ] Клієнт оформляє → в дашборді з'являється без F5
- [ ] Статус змінюється
- [ ] Помилки показуються адекватно

### Commit
```
Phase 11: Frontend (client page + dashboard with SignalR)
```

---

## Phase 12 — Docker Fіnal + README (1-2 год)

### Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/Bakery.Api -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Bakery.Api.dll"]
```

### docker-compose.yml

```yaml
services:
  postgres:
    image: postgres:16
    environment:
      POSTGRES_DB: bakery
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
    ports: ["5432:5432"]
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres"]
      interval: 5s
    volumes: [pgdata:/var/lib/postgresql/data]

  api:
    build: .
    ports: ["5000:8080"]
    environment:
      ConnectionStrings__DefaultConnection: "Host=postgres;Port=5432;Database=bakery;Username=postgres;Password=postgres"
    depends_on:
      postgres:
        condition: service_healthy

volumes:
  pgdata:
```

**Перевірити:** `docker compose up --build` з нуля → все піднімається без додаткових команд. Міграції автоматично.

### README.md

Структура:
- Що це (2-3 речення)
- Стек
- Запуск: `docker compose up --build`
- URLs: Swagger, SignalR, frontend
- Тести: `dotnet test`
- Скріншоти (опційно)

### Фінальний Прогон

1. `git clone`
2. `docker compose up --build`
3. Swagger → POST /orders → 201
4. Frontend → замовлення → дашборд видит
5. `dotnet test` → зелені

### Checkpoint

- [ ] `docker compose up --build` з нуля → готово
- [ ] README зрозумілий
- [ ] Тести зелені
- [ ] Swagger повна

### Commit
```
Phase 12: Production-ready Docker setup, README, final polish
```

---

## Пріоритети якщо горить час

Різати в порядку:
1. Frontend (Phase 11) → show via Swagger
2. Rate limiting → IP-based (быстро)
3. Cost calculation + low-stock → не критичні

**НЕ різати:**
- Phase 4 (PlaceOrder)
- Phase 5 (Cancel)
- Phase 8 (SignalR)
- Phase 9.1 (AutoCancellation)
- Phase 10 (ядро тести)

---

## Daily Checklist

**На початку дня:**
- Який Phase активний? (див. status вище)
- Що робити сьогодні? (читай Phase опис)
- До якого checkpoint дійти?

**В кінці дня:**
- Checkpoint пройдений?
- Всі файли закомітені?
- Яка наступна фаза?

---

## Як отримати допомогу

Якщо застряг > 30 хв:
1. Перевір checkpoint цієї фази
2. Прочитай "Ловушки" секцію
3. Якщо все ще застряг — це питання, запиши в новому чаті

**Це текст для копіювання — просто вставляй в контекст наступного Claude.**
