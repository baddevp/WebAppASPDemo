using Microsoft.EntityFrameworkCore;
using WebAppDemo.Models;

namespace WebAppDemo.Services
{
    public interface IMonHocService
    {
        Task<IEnumerable<MonHoc>> GetAllMonHocAsync();
    }

    public class MonHocService : IMonHocService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;

        public MonHocService(IDbContextFactory<ApplicationDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public async Task<IEnumerable<MonHoc>> GetAllMonHocAsync()
        {
            await using var context = _dbContextFactory.CreateDbContext();
            var monHocs = await context.MonHocs.ToListAsync();
            return monHocs;
        }
    }
}
