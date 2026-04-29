namespace Bakery.Core.DTOs.Orders;

public record OrderFilter(
    DateTimeOffset? From,
    DateTimeOffset? To,
    string? Status,
    string? Phone,
    int Page = 1,
    int PageSize = 20
);
    