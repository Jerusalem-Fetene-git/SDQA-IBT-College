namespace SelamLibrary.Api.Common;

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int Limit,
    int Total);