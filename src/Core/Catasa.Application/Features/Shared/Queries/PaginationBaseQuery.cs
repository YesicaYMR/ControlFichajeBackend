namespace Catasa.Application.Features.Shared.Queries;
public class PaginationBaseQuery
{
    public string? Search { get; set; }
    public string? Sort { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 1000;
    
}