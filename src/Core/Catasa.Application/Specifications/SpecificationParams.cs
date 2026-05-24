namespace Catasa.Application.Specifications;

public abstract class SpecificationParams
{
    public string? Sort { get; set; }

    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 1000;

    public string? Search { get; set; }
}