using CateringLab.Data;
using CateringLab.Models;
using Microsoft.EntityFrameworkCore;
namespace CateringLab.Repositories;
public class OrderRepository(CateringDbContext db)
{
    public Task<List<Order>> All() => db.Orders.Include(x => x.Items).ThenInclude(x => x.Dish).OrderByDescending(x => x.Id).ToListAsync();
    public Task<Order?> Get(int id) => db.Orders.Include(x => x.Items).ThenInclude(x => x.Dish).FirstOrDefaultAsync(x => x.Id == id);
    public async Task Add(Order order) { db.Orders.Add(order); await db.SaveChangesAsync(); }
    public Task Save() => db.SaveChangesAsync();
}
