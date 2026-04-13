using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Core.Core;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Core.Repository
{
    public class Repository<TModel> : IRepository<TModel> where TModel : BaseEntity, new()
    {
        private readonly VipRechargeSystemDbContext _context;
        private readonly DbSet<TModel> _dbset;

        public Repository(VipRechargeSystemDbContext context)
        {
            this._context = context;
            this._dbset = context.Set<TModel>();
        }
        public IQueryable<TModel> AsQueryable(Expression<Func<TModel, bool>> expression)
        {
            return _dbset.Where(expression);
        }
        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public IQueryable<TModel> GetFirst(Expression<Func<TModel, bool>> expression)
        {
            return _dbset.Where(expression);
        }
        public IQueryable<TModel> GetList(Expression<Func<TModel, bool>> expression)
        {
            return _dbset.Where(expression);
        }
        public IQueryable<TModel> GetList(Expression<Func<TModel, bool>> expression, int page = 1, int take = 10)
        {
            int skip = (page - 1) * take;
            return _dbset.Where(expression).OrderByDescending(m => m.Id).Skip(skip).Take(take);
        }
        public TModel Add(TModel model)
        {
            _dbset.Add(model);
            var result = SaveChanges();
            if (result >= 0)
                return model;
            else
                return null;
        }
        public async Task<TModel> AddAsync(TModel model)
        {
            await _dbset.AddAsync(model);
            var result = await SaveChangesAsync();
            if (result >= 0)
                return model;
            else
                return null;
        }
        public TModel Update(TModel model)
        {
            _dbset.Update(model);
            var result = SaveChanges();
            if (result >= 0)
                return model;
            else
                return null;
        }
        public async Task<TModel> UpdateAsync(TModel model)
        {
            _dbset.Update(model);
            var result = await SaveChangesAsync();
            if (result >= 0)
                return model;
            else
                return null;
        }
        public TModel Delete(TModel model)
        {
            _dbset.Remove(model);
            var result = SaveChanges();
            if (result >= 0)
                return model;
            else
                return null;
        }
        public async Task<TModel> DeleteAsync(TModel model)
        {
            _dbset.Remove(model);
            var result = await SaveChangesAsync();
            if (result >= 0)
                return model;
            else
                return null;
        }
    }
}