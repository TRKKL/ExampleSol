using Example.API.Data;
using Example.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Example.API.Services
{
    public class ServiceBase<TModel> : IServiceBase<TModel> where TModel : class, new()
    {
        protected AppDbContext Db { get; }

        public ServiceBase(AppDbContext appDbContext)
        {
            Db = appDbContext;
        }

        [HttpPost(nameof(AddAsync))]
        public virtual async Task<TModel> AddAsync(TModel entity)
        {
            await Db.Set<TModel>().AddAsync(entity);
            await Db.SaveChangesAsync();
            return entity;
        }

        [HttpPost(nameof(DeleteAsync))]
        public virtual async Task<TModel> DeleteAsync(TModel entity)
        {
            Db.Set<TModel>().Remove(entity);
            await Db.SaveChangesAsync();
            return entity;
        }

        [HttpPost(nameof(GetAllAsync))]
        public virtual Task<List<TModel>> GetAllAsync()
            => Db.Set<TModel>().AsNoTracking().ToListAsync();

        [HttpPost(nameof(GetAsync))]
        public virtual async Task<TModel> GetAsync(int id)
        {
            var entity = await Db.Set<TModel>().FindAsync(id);
            if (entity is null)
                throw new KeyNotFoundException($"{typeof(TModel).Name}({id}) bulunamadı.");

            return entity;
        }

        [HttpPost(nameof(UpdateAsync))]
        public virtual async Task<TModel> UpdateAsync(TModel entity)
        {
            Db.Set<TModel>().Update(entity);
            await Db.SaveChangesAsync();
            return entity;
        }
    }
}
