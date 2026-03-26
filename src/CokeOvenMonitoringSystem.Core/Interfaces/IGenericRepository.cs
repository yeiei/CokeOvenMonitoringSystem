using System.Linq.Expressions;
using CokeOvenMonitoringSystem.Shared.Models;

namespace CokeOvenMonitoringSystem.Core.Interfaces
{
    /// <summary>
    /// 通用仓储接口
    /// </summary>
    public interface IGenericRepository<T> where T : class
    {
        /// <summary>
        /// 获取所有实体
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// 条件获取实体
        /// </summary>
        Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// 获取单个实体
        /// </summary>
        Task<T?> GetSingleAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// 根据 ID 获取实体
        /// </summary>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// 添加实体
        /// </summary>
        Task AddAsync(T entity);

        /// <summary>
        /// 批量添加
        /// </summary>
        Task AddRangeAsync(IEnumerable<T> entities);

        /// <summary>
        /// 更新实体
        /// </summary>
        Task UpdateAsync(T entity);

        /// <summary>
        /// 删除实体
        /// </summary>
        Task DeleteAsync(T entity);

        /// <summary>
        /// 批量删除
        /// </summary>
        Task DeleteRangeAsync(IEnumerable<T> entities);

        /// <summary>
        /// 保存更改
        /// </summary>
        Task<int> SaveChangesAsync();
    }

    /// <summary>
    /// 通用查询接口
    /// </summary>
    public interface IQueryableRepository<T> where T : class
    {
        /// <summary>
        /// 获取 IQueryable 查询
        /// </summary>
        IQueryable<T> AsQueryable();
    }
}