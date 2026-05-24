using Catasa.Application.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Catasa.Infrastructure.Specification;

public class SpecificationEvaluator<TEntity> where TEntity : class
{
    public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, ISpecification<TEntity> specification)
    {

        if (specification.Criteria != null)
        {
            inputQuery = inputQuery.Where(specification.Criteria);
        }

        if (specification.OrderBy != null)
        {
            inputQuery = inputQuery.OrderBy(specification.OrderBy);
        }
        else if (specification.OrderByDescending != null)
        {
            inputQuery = inputQuery.OrderByDescending(specification.OrderByDescending);
        }

        if (specification.IsPagingEnable)
        {
            inputQuery = inputQuery.Skip(specification.Skip).Take(specification.Take);
        }

        inputQuery = specification.Includes!.Aggregate(inputQuery, (current, include) => current.Include(include)).AsSplitQuery().AsNoTracking();

        return inputQuery;
    }
}