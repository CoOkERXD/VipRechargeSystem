using System.Linq.Expressions;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Core.Repository
{
    public interface IRepository<TModel> where TModel : BaseEntity, new()
    {
        TModel Add(TModel model);
        Task<TModel> AddAsync(TModel model);
        IQueryable<TModel> AsQueryable(Expression<Func<TModel, bool>> expression);
        TModel Delete(TModel model);
        Task<TModel> DeleteAsync(TModel model);
        IQueryable<TModel> GetFirst(Expression<Func<TModel, bool>> expression);
        IQueryable<TModel> GetList(Expression<Func<TModel, bool>> expression);
        IQueryable<TModel> GetList(Expression<Func<TModel, bool>> expression, int page = 1, int take = 10);
        int SaveChanges();
        Task<int> SaveChangesAsync();
        TModel Update(TModel model);
        Task<TModel> UpdateAsync(TModel model);
    }
}