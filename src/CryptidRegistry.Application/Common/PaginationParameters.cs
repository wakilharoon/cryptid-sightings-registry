namespace CryptidRegistry.Application.Common;

public sealed class PaginationParameters
{
    private const int MaxPageSize = 100;
    private const int DefaultPageSize = 20;

    public int? Page { get; set; }
    public int? PageSize { get; set; }

    public (int Page, int PageSize) Normalized()
    {
        var page = Page is null or < 1 ? 1 : Page.Value;
        var pageSize = PageSize switch
        {
            null or < 1 => DefaultPageSize,
            > MaxPageSize => MaxPageSize,
            _ => PageSize.Value
        };
        return (page, pageSize);
    }
}