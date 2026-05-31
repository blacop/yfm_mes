using System.Linq.Expressions;
using YFM.Domain.Entities;

namespace YFM.Domain.Interfaces.Repositories;

/// <summary>通用仓储接口</summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task UpdateAsync(T entity, CancellationToken ct = default);
    Task DeleteAsync(T entity, CancellationToken ct = default);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);

    /// <summary>返回可组合的 IQueryable，供读侧 Handler 自由裁剪</summary>
    IQueryable<T> AsQueryable();

    /// <summary>分页查询</summary>
    Task<(IReadOnlyList<T> Items, int Total)> GetPagedAsync(
        Expression<Func<T, bool>>? predicate,
        int pageIndex,
        int pageSize,
        Expression<Func<T, object>>? orderBy = null,
        bool descending = false,
        CancellationToken ct = default);
}
