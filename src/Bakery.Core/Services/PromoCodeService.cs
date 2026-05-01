using Bakery.Core.DTOs.PromoCodes;
using Bakery.Core.Entities;
using Bakery.Core.Exceptions;
using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;

namespace Bakery.Core.Services;
public class PromoCodeService(IPromoCodeRepository promoCodeRepository, IUnitOfWork unitOfWork) : IPromoCodeService
{
    public async Task<PromoValidationResult> ValidateAsync(string code, CancellationToken ct = default)
    {
        var promoCode = await promoCodeRepository.GetByCodeAsync(code, ct);
        if (promoCode is null) 
            return new PromoValidationResult { IsValid = false, ErrorCode = "PROMO_NOT_FOUND" };
        if (!promoCode.IsActive) 
            return new PromoValidationResult { IsValid = false, ErrorCode = "PROMO_INACTIVE" };
        if (promoCode.ValidTo < DateOnly.FromDateTime(DateTime.UtcNow))
            return new PromoValidationResult { IsValid = false, ErrorCode = "PROMO_EXPIRED" };
        if (promoCode.CurrentUses >= promoCode.MaxUses)          
            return new PromoValidationResult { IsValid = false, ErrorCode = "PROMO_MAX_USES" };
        return new PromoValidationResult { IsValid = true,DiscountPercent = promoCode.DiscountPercent };   
    }
    public async Task<List<PromoCodeResponse>> GetAllAsync(CancellationToken ct)
    {
        var promoCodes = await promoCodeRepository.GetAllAsync(ct);
        return promoCodes.Select(p=> new PromoCodeResponse()
        {
            Id = p.Id,
            Code = p.Code,
            DiscountPercent = p.DiscountPercent,
            ValidFrom = p.ValidFrom,
            ValidTo = p.ValidTo,
            MaxUses = p.MaxUses,
            CurrentUses = p.CurrentUses,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt
        }).ToList();
    }
    public async Task<PromoCodeResponse> CreateAsync(CreatePromoCodeRequest request,CancellationToken ct = default)
    {
        if(!await promoCodeRepository.IsCodeUniqueAsync(request.Code,ct)) 
            throw new DuplicateException("PROMO_CODE_EXISTS");
        if(request.ValidFrom < DateOnly.FromDateTime(DateTime.UtcNow))
            throw new PromoCodeException("PROMO_CODE_VALID_FROM_PAST");
        if(request.ValidTo < request.ValidFrom)
            throw new PromoCodeException("PROMO_CODE_VALID_TO_PAST");
        var promoCode = new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = request.Code,
            DiscountPercent = request.DiscountPercent,
            ValidFrom = request.ValidFrom,
            ValidTo = request.ValidTo,
            MaxUses = request.MaxUses,
            CurrentUses = 0,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };
        await promoCodeRepository.AddAsync(promoCode, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new PromoCodeResponse
        {
            Id = promoCode.Id,
            Code = promoCode.Code,
            DiscountPercent = promoCode.DiscountPercent,
            ValidFrom = promoCode.ValidFrom,
            ValidTo = promoCode.ValidTo,
            MaxUses = promoCode.MaxUses,
            CurrentUses = promoCode.CurrentUses,
            IsActive = promoCode.IsActive,
            CreatedAt = promoCode.CreatedAt
        };
    }
    public async Task DeleteAsync(Guid id,CancellationToken ct = default)
    {
        var promoCode = await promoCodeRepository.GetByIdAsync(id,ct);
        if(promoCode is null)
            throw new NotFoundException("PROMO_CODE_NOT_FOUND");
        if(promoCode.CurrentUses > 0)
            throw new DuplicateException("PROMO_IN_USE");
        promoCodeRepository.Delete(promoCode);
        await unitOfWork.SaveChangesAsync(ct);
    }
}