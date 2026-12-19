using CateringLab.Repositories;
using CateringLab.Schemas;
using CateringLab.Models;
namespace CateringLab.Services;
public class DishService(IDishRepository repository)
{
    public static DishResponse Map(Dish d) => new(d.Id, d.Name, d.Category, d.PriceKopecks / 100m);
    private static long Price(DishRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.Name) || string.IsNullOrWhiteSpace(r.Category)) throw new ServiceException(400, "Название и категория обязательны");
        if (r.Price < 0 || r.Price > 1000000 || decimal.Round(r.Price, 2) != r.Price) throw new ServiceException(400, "Цена должна быть от 0 до 1000000 рублей с точностью до копейки");
        return (long)(r.Price * 100);
    }
    public async Task<List<DishResponse>> All() => (await repository.GetAllAsync()).Select(Map).ToList();
    public async Task<DishResponse> Get(int id) => Map(await repository.GetByIdAsync(id) ?? throw new ServiceException(404, "Блюдо не найдено"));
    public async Task<DishResponse> Create(DishRequest r) => Map(await repository.AddAsync(r.Name, r.Category, Price(r)));
    public async Task<DishResponse> Update(int id, DishRequest r)
    {
        if (!await repository.UpdateAsync(id, r.Name, r.Category, Price(r))) throw new ServiceException(404, "Блюдо не найдено");
        return await Get(id);
    }
    public async Task Delete(int id)
    {
        try { if (!await repository.DeleteAsync(id)) throw new ServiceException(404, "Блюдо не найдено"); }
        catch (InvalidOperationException) { throw new ServiceException(409, "Блюдо используется в заказах"); }
    }
}
