using IranianShop.Domain.Common;
using IranianShop.Infrastructure.ApploicationDbContext;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace IranianShop.Infrastructure.Infrastructure.Implementation
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly IranianShopDbContext _dbContext;
        private readonly DbSet<TEntity> _dbset;
        public Repository(IranianShopDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbset = _dbContext.Set<TEntity>();
        }

        #region NormalMethods
        public IQueryable<TEntity> GetEntitiesQueryable()
        {
            return _dbset.AsQueryable<TEntity>();
        }


        public List<TEntity> GetEntities()
        {
            return _dbset.ToList();
        }

        public List<TEntity> GetEntitiesByCondition(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset;

            if (expression is not null)
            {
                query = query.Where(expression);
            }

            if (includes is not null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (orderby is not null)
            {
                query = orderby(query);
            }

            return query.ToList();
        }

        public List<TEntity> GetEntitiesByFilter(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, int take = 0, int skip = 0, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset;

            if (expression is not null)
            {
                query = query.Where(expression);
            }

            if (includes is not null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (orderby is not null)
            {
                query = orderby(query);
            }

            if (take != 0 && skip != 0)
            {
                return query.Skip(skip).Take(take).ToList();
            }

            if (take != 0)
            {
                return query.Take(take).ToList();
            }

            if (skip != 0)
            {
                return query.Skip(skip).ToList();
            }

            return query.ToList();
        }

        public TEntity GetEntityById(string id)
        {
            return _dbset.Find(id);
        }

        public TEntity GetEntityByCondition(Expression<Func<TEntity, bool>> expression, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset;

            if (expression is not null)
            {
                query = query.Where(expression);
            }

            if (includes is not null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return query.SingleOrDefault();
        }

        public void InsertEntity(TEntity entity)
        {
            entity.Id = Guid.NewGuid().ToString();
            entity.DateCreated = DateTime.Now;
            entity.DateModified = DateTime.Now;
            entity.DateOfHiding = null;
            entity.Hidden = false;
            _dbset.Add(entity);
        }

        public void UpdateEntity(TEntity entity)
        {
            entity.DateModified = DateTime.Now;
            _dbset.Update(entity);
        }

        public void DeleteEntityByCondition(Expression<Func<TEntity, bool>> expression)
        {
            IQueryable<TEntity> result = _dbset.Where(expression);
            foreach (var item in result)
            {
                item.Hidden = true;
                item.DateOfHiding = DateTime.Now;
            }
        }

        public void DeleteEntityById(string id)
        {
            TEntity entity = GetEntityById(id);
            entity.DateOfHiding = DateTime.Now;
            entity.Hidden = true;
        }

        public void DeleteEntity(TEntity entity)
        {
            entity.Hidden = true;
            entity.DateOfHiding = DateTime.Now;
        }

        public bool EntityExists(Expression<Func<TEntity, bool>> expression)
        {
            return _dbset.Any(expression);
        }

        public int CountEntity()
        {
            return _dbset.Count();
        }

        public int CountEntity(Expression<Func<TEntity, bool>> expression)
        {
            return _dbset.Where(expression).Count();
        }

        public bool SaveChange()
        {
            int result = _dbContext.SaveChanges();
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region AsyncMethods

        public async Task<List<TEntity>> GetEntitiesAsync()
        {
            return await _dbset.ToListAsync();
        }

        public async Task<List<TEntity>> GetEntitiesByConditionAsync(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset;

            if (expression is not null)
            {
                query = query.Where(expression);
            }

            if (includes is not null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (orderby is not null)
            {
                query = orderby(query);
            }

            return await query.ToListAsync();
        }

        public async Task<TEntity> GetEntityByConditionAsync(Expression<Func<TEntity, bool>> expression, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset;

            if (expression is not null)
            {
                query = query.Where(expression);
            }

            if (includes is not null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.SingleOrDefaultAsync();
        }
        public async Task<List<TEntity>> GetEntitiesByFilterAsync(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, int take = 0, int skip = 0, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset;

            if (expression is not null)
            {
                query = query.Where(expression);
            }

            if (includes is not null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (orderby is not null)
            {
                query = orderby(query);
            }

            if (take != 0 && skip != 0)
            {
                return await query.Skip(skip).Take(take).ToListAsync();
            }

            if (take != 0)
            {
                return await query.Take(take).ToListAsync();
            }

            if (skip != 0)
            {
                return await query.Skip(skip).ToListAsync();
            }

            return await query.ToListAsync();
        }

        public async Task<TEntity> GetEntityByIdAsync(string id)
        {
            return await _dbset.FindAsync(id);
        }

        public async Task InsertEntityAsync(TEntity entity)
        {
            entity.Id = Guid.NewGuid().ToString();
            entity.DateCreated = DateTime.Now;
            entity.DateModified = DateTime.Now;
            entity.DateOfHiding = null;
            entity.Hidden = false;
            await _dbset.AddAsync(entity);
        }

        public async Task DeleteEntityByIdAsync(string id)
        {
            TEntity entity = await GetEntityByIdAsync(id);
            entity.Hidden = true;
            entity.DateOfHiding = DateTime.Now;
        }

        public async Task<bool> SaveChangeAsync()
        {
            int result = await _dbContext.SaveChangesAsync();
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<int> CountEntityAsync()
        {
            return await _dbset.CountAsync();
        }

        public async Task<int> CountEntityAsync(Expression<Func<TEntity, bool>> expression)
        {
            return await _dbset.Where(expression).CountAsync();
        }

        public async Task<bool> EntityExistsAsync(Expression<Func<TEntity, bool>> expression)
        {
            return await _dbset.AnyAsync(expression);
        }


        #endregion

        #region Dispose

        #region NormalMethod
        private bool _dispose = false;
        protected void Dispose(bool disposed)
        {
            if (!_dispose && disposed)
            {
                _dbContext.Dispose();
            }
            _dispose = true;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion

        #region AsyncMethod

        public async ValueTask DisposeAsync()
        {
            await DisposeAsyncCore();
            Dispose(false);
            GC.SuppressFinalize(this);
        }
        public virtual async ValueTask DisposeAsyncCore()
        {
            await _dbContext.DisposeAsync();
        }

       


        #endregion

        #endregion
    }
}
