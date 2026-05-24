using System.Collections;
using catasa.Application.Persistence;
using Catasa.Infrastructure.Persistence;

namespace Catasa.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private Hashtable? _repositories;

    private readonly DBContext _dbContext;

    public UnitOfWork(DBContext dbContext)
    {
        _dbContext = dbContext;
    }
        
    
    public async Task<int> Complete()
    {
        try{
            return await _dbContext.SaveChangesAsync();
        }
        catch(Exception ex)
        {
            throw new Exception("Error: " + ex.Message);
        }
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }

    public IAsyncRepository<T> Repository<T>() where T : class
    {
        if (_repositories == null)
            _repositories = new Hashtable();

        var type = typeof(T).Name;

        if (!_repositories.ContainsKey(type))
        {
            var repositoryType = typeof(RepositoryBase<>);
            var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(T)), _dbContext);
            _repositories.Add(type, repositoryInstance);
        }

        return (IAsyncRepository<T>)_repositories[type]!;
    }
}