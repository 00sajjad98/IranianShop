using IranianShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace IranianShop.Infrastructure.Infrastructure.Interface
{
    public interface IRepository<TEntity> : IDisposable, IAsyncDisposable where TEntity : BaseEntity
    {
        #region NormalMethods
        IQueryable<TEntity> GetEntitiesQueryable();
        List<TEntity> GetEntities();
        List<TEntity> GetEntitiesByCondition(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, params Expression<Func<TEntity, object>>[] includes);
        List<TEntity> GetEntitiesByFilter(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, int take = 0, int skip = 0, params Expression<Func<TEntity, object>>[] includes);
        TEntity GetEntityById(string id);
        TEntity GetEntityByCondition(Expression<Func<TEntity, bool>> expression, params Expression<Func<TEntity, object>>[] includes);

        void InsertEntity(TEntity entity);
        void UpdateEntity(TEntity entity);
        void DeleteEntity(TEntity entity);
        void DeleteEntityById(string id);
        void DeleteEntityByCondition(Expression<Func<TEntity, bool>> expression);

        bool SaveChange();

        bool EntityExists(Expression<Func<TEntity, bool>> expression);
        int CountEntity();
        int CountEntity(Expression<Func<TEntity, bool>> expression);

        #endregion

        #region AsyncMethods

        Task<List<TEntity>> GetEntitiesAsync();
        Task<List<TEntity>> GetEntitiesByConditionAsync(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, params Expression<Func<TEntity, object>>[] includes);
        Task<List<TEntity>> GetEntitiesByFilterAsync(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, int take = 0, int skip = 0, params Expression<Func<TEntity, object>>[] includes);

        Task<TEntity> GetEntityByIdAsync(string id);
        Task<TEntity> GetEntityByConditionAsync(Expression<Func<TEntity, bool>> expression, params Expression<Func<TEntity, object>>[] includes);

        Task InsertEntityAsync(TEntity entity);
        Task DeleteEntityByIdAsync(string id);

        Task<bool> EntityExistsAsync(Expression<Func<TEntity, bool>> expression);
        Task<bool> SaveChangeAsync();

        Task<int> CountEntityAsync();
        Task<int> CountEntityAsync(Expression<Func<TEntity, bool>> expression);


        #endregion
    }
}
