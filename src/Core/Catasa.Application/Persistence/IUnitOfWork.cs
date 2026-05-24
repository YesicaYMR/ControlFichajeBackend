using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace catasa.Application.Persistence;

public interface IUnitOfWork : IDisposable
{
    IAsyncRepository<TEntity> Repository<TEntity>() where TEntity : class;
    Task<int> Complete();
    
}