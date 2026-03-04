using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Data;
using System.Linq.Expressions;

namespace MyApp.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }

    public override async Task<IEnumerable<Product>> FindAsync(Expression<Func<Product, bool>> predicate)
        => await _dbSet.Include(p => p.Category).Where(predicate).ToListAsync();
}
