using System.Linq.Expressions;
using Catasa.Application.Specifications;

namespace catasa.Application.Persistence;
public interface IAsyncRepository<T> where T : class
{
/// <summary>
/// Obtiene todos los registros de la entidad.
/// </summary>
Task<IReadOnlyList<T>> GetAllAsync();

/// <summary>
/// Obtiene una lista de entidades filtradas por una condición.
/// </summary>
/// <param name="predicate">Expresión de filtrado.</param>
Task<IReadOnlyList<T>> GetAsync(Expression<Func<T, bool>> predicate);

/// <summary>
/// Obtiene una lista de entidades con filtro, ordenación e inclusión opcional de relaciones mediante string.
/// </summary>
/// <param name="predicate">Condición de filtrado.</param>
/// <param name="orderBy">Función de ordenación.</param>
/// <param name="includeString">Propiedades de navegación a incluir (separadas por coma o cadena).</param>
/// <param name="disableTracking">Indica si se desactiva el tracking de EF Core.</param>
Task<IReadOnlyList<T>> GetAsync(
    Expression<Func<T, bool>>? predicate,
    Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy,
    string? includeString,
    bool disableTracking = true);

/// <summary>
/// Obtiene una lista de entidades con filtro, ordenación e inclusiones mediante expresiones lambda.
/// </summary>
/// <param name="predicate">Condición de filtrado.</param>
/// <param name="orderBy">Función de ordenación.</param>
/// <param name="includes">Lista de expresiones de navegación a incluir.</param>
/// <param name="disableTracking">Indica si se desactiva el tracking de EF Core.</param>
Task<IReadOnlyList<T>> GetAsync(
    Expression<Func<T, bool>>? predicate,
    Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
    List<Expression<Func<T, object>>>? includes = null,
    bool disableTracking = true);

/// <summary>
/// Obtiene una única entidad con filtro y posibles inclusiones.
/// </summary>
/// <param name="predicate">Condición de búsqueda.</param>
/// <param name="includes">Relaciones a incluir.</param>
/// <param name="disableTracking">Indica si se desactiva el tracking de EF Core.</param>
Task<T> GetEntityAsync(
    Expression<Func<T, bool>>? predicate,
    List<Expression<Func<T, object>>>? includes = null,
    bool disableTracking = true);

/// <summary>
/// Obtiene una entidad por su identificador.
/// </summary>
/// <param name="id">Identificador de la entidad.</param>
Task<T> GetByIdAsync(int id);

/// <summary>
/// Añade una entidad de forma asíncrona y la guarda en base de datos.
/// </summary>
/// <param name="entity">Entidad a añadir.</param>
Task<T> AddAsync(T entity);

/// <summary>
/// Actualiza una entidad de forma asíncrona.
/// </summary>
/// <param name="entity">Entidad a actualizar.</param>
Task<T> UpdateAsync(T entity);

/// <summary>
/// Elimina una entidad de forma asíncrona.
/// </summary>
/// <param name="entity">Entidad a eliminar.</param>
Task DeleteAsync(T entity);

/// <summary>
/// Añade una entidad al contexto sin guardar cambios.
/// </summary>
/// <param name="entity">Entidad a añadir.</param>
void AddEntity(T entity);

/// <summary>
/// Actualiza una entidad en el contexto sin guardar cambios.
/// </summary>
/// <param name="entity">Entidad a actualizar.</param>
void UpdateEntity(T entity);

/// <summary>
/// Elimina una entidad del contexto sin guardar cambios.
/// </summary>
/// <param name="entity">Entidad a eliminar.</param>
void DeleteEntity(T entity);

/// <summary>
/// Añade un conjunto de entidades al contexto.
/// </summary>
/// <param name="entities">Lista de entidades a añadir.</param>
void AddRange(List<T> entities);

/// <summary>
/// Elimina un conjunto de entidades del contexto.
/// </summary>
/// <param name="entities">Lista de entidades a eliminar.</param>
void DeleteRange(IReadOnlyList<T> entities);

/// <summary>
/// Obtiene una entidad por su identificador con una especificación.
/// </summary>
/// <param name="spec">Especificación de búsqueda.</param>
/// <returns>La entidad encontrada o null.</returns>
Task<T> GetByIdWithSpec(ISpecification<T> spec);

/// <summary>
/// Obtiene todas las entidades que coinciden con una especificación.
/// </summary>
/// <param name="spec">Especificación de búsqueda.</param>
/// <returns>Una lista de entidades que coinciden con la especificación.</returns>
Task<IReadOnlyList<T>> GetAllWithSpec(ISpecification<T> spec);

/// <summary>
/// Cuenta el número de entidades que coinciden con una especificación.
/// </summary>
/// <param name="spec">Especificación de búsqueda.</param>
/// <returns>El número de entidades que coinciden con la especificación.</returns>
Task<int> CountAsync(ISpecification<T> spec);

}