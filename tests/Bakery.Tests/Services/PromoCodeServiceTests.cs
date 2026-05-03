using Bakery.Core.DTOs.PromoCodes;
using Bakery.Core.Entities;
using Bakery.Core.Exceptions;
using Bakery.Core.Interfaces;
using Bakery.Core.Interfaces.Repositories;
using Bakery.Core.Services;
using Bakery.Tests.Helpers;
using Moq;

namespace Bakery.Tests.Services;

public class PromoCodeServiceTests
{
    private readonly Mock<IPromoCodeRepository> _promoRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private PromoCodeService CreateSut() => new(_promoRepo.Object, _uow.Object);

    // ─── ValidateAsync ─────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_ValidPromo_ReturnsIsValidTrueWithDiscount()
    {
        var promo = TestData.ActivePromo("SAVE10", discount: 10m);
        _promoRepo.Setup(r => r.GetByCodeAsync("SAVE10", It.IsAny<CancellationToken>()))
            .ReturnsAsync(promo);

        var sut = CreateSut();
        var result = await sut.ValidateAsync("SAVE10");

        Assert.True(result.IsValid);
        Assert.Equal(10m, result.DiscountPercent);
    }

    [Fact]
    public async Task Validate_PromoNotFound_ReturnsInvalidWithCode()
    {
        _promoRepo.Setup(r => r.GetByCodeAsync("NOPE", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PromoCode?)null);

        var sut = CreateSut();
        var result = await sut.ValidateAsync("NOPE");

        Assert.False(result.IsValid);
        Assert.Equal("PROMO_NOT_FOUND", result.ErrorCode);
    }

    [Fact]
    public async Task Validate_InactivePromo_ReturnsInvalid()
    {
        var promo = TestData.ActivePromo();
        promo.IsActive = false;
        _promoRepo.Setup(r => r.GetByCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(promo);

        var sut = CreateSut();
        var result = await sut.ValidateAsync("SAVE10");

        Assert.False(result.IsValid);
        Assert.Equal("PROMO_INACTIVE", result.ErrorCode);
    }

    [Fact]
    public async Task Validate_ExpiredPromo_ReturnsInvalid()
    {
        var promo = TestData.ActivePromo();
        promo.ValidTo = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1));
        _promoRepo.Setup(r => r.GetByCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(promo);

        var sut = CreateSut();
        var result = await sut.ValidateAsync("SAVE10");

        Assert.False(result.IsValid);
        Assert.Equal("PROMO_EXPIRED", result.ErrorCode);
    }

    [Fact]
    public async Task Validate_MaxUsesReached_ReturnsInvalid()
    {
        var promo = TestData.ActivePromo();
        promo.MaxUses = 10;
        promo.CurrentUses = 10;
        _promoRepo.Setup(r => r.GetByCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(promo);

        var sut = CreateSut();
        var result = await sut.ValidateAsync("SAVE10");

        Assert.False(result.IsValid);
        Assert.Equal("PROMO_MAX_USES", result.ErrorCode);
    }

    // ─── DeleteAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_PromoNotInUse_Deletes()
    {
        var promo = TestData.ActivePromo();
        promo.CurrentUses = 0;
        _promoRepo.Setup(r => r.GetByIdAsync(promo.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(promo);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);

        var sut = CreateSut();
        await sut.DeleteAsync(promo.Id);

        _promoRepo.Verify(r => r.Delete(promo), Times.Once);
    }

    [Fact]
    public async Task Delete_PromoInUse_ThrowsDuplicateException()
    {
        var promo = TestData.ActivePromo();
        promo.CurrentUses = 1;
        _promoRepo.Setup(r => r.GetByIdAsync(promo.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(promo);

        var sut = CreateSut();
        await Assert.ThrowsAsync<DuplicateException>(() => sut.DeleteAsync(promo.Id));
    }

    [Fact]
    public async Task Delete_PromoNotFound_ThrowsNotFoundException()
    {
        _promoRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PromoCode?)null);

        var sut = CreateSut();
        await Assert.ThrowsAsync<NotFoundException>(() => sut.DeleteAsync(Guid.NewGuid()));
    }

    // ─── CreateAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedPromo()
    {
        var request = new CreatePromoCodeRequest
        {
            Code = "NEW20",
            DiscountPercent = 20m,
            ValidFrom = DateOnly.FromDateTime(DateTime.UtcNow),
            ValidTo = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)),
            MaxUses = 50
        };
        _promoRepo.Setup(r => r.IsCodeUniqueAsync("NEW20", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _promoRepo.Setup(r => r.AddAsync(It.IsAny<PromoCode>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);

        var sut = CreateSut();
        var result = await sut.CreateAsync(request);

        Assert.Equal("NEW20", result.Code);
        Assert.Equal(20m, result.DiscountPercent);
        Assert.Equal(0, result.CurrentUses);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task Create_DuplicateCode_ThrowsDuplicateException()
    {
        var request = new CreatePromoCodeRequest
        {
            Code = "EXISTS",
            DiscountPercent = 10m,
            ValidFrom = DateOnly.FromDateTime(DateTime.UtcNow),
            ValidTo = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
            MaxUses = 10
        };
        _promoRepo.Setup(r => r.IsCodeUniqueAsync("EXISTS", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var sut = CreateSut();
        await Assert.ThrowsAsync<DuplicateException>(() => sut.CreateAsync(request));
    }
}
