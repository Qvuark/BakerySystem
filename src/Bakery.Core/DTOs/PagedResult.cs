namespace Bakery.Core.DTOs;

public record PagedResult<T>(
    int Total,
    int Page,
    int PageSize,
    List<T> Items
);