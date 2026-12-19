using CateringLab.Models;
using CateringLab.Repositories;
using CateringLab.Schemas;
namespace CateringLab.Services;
public class OrderService(OrderRepository orders, IDishRepository dishes)
{
    private static OrderResponse Map(Order o) => new(o.Id, o.CreatedAtUtc, o.Status,
        o.Items.Select(i => new OrderItemResponse(i.DishId, i.Dish.Name, i.Quantity, i.UnitPriceKopecks / 100m, i.Quantity * i.UnitPriceKopecks / 100m)).ToList(),
        o.Items.Sum(i => i.Quantity * i.UnitPriceKopecks / 100m));
    public async Task<List<OrderResponse>> All() => (await orders.All()).Select(Map).ToList();
    public async Task<OrderResponse> Get(int id) => Map(await orders.Get(id) ?? throw new ServiceException(404, "Заказ не найден"));
    public async Task<OrderResponse> Create(OrderRequest request)
    {
        if (request.Items is null || request.Items.Count is < 1 or > 100 || request.Items.Any(x => x is null || x.Quantity is < 1 or > 10000)) throw new ServiceException(400, "Заказ должен содержать от 1 до 100 позиций с количеством от 1 до 10000");
        var order = new Order();
        foreach (var group in request.Items.GroupBy(x => x.DishId))
        {
            var dish = await dishes.GetByIdAsync(group.Key) ?? throw new ServiceException(404, $"Блюдо №{group.Key} не найдено");
            var quantity = group.Sum(x => x.Quantity);
            if (quantity > 10000) throw new ServiceException(400, "Суммарное количество одного блюда не может превышать 10000");
            order.Items.Add(new OrderItem { DishId = dish.Id, Quantity = quantity, UnitPriceKopecks = dish.PriceKopecks });
        }
        await orders.Add(order);
        return await Get(order.Id);
    }
    public async Task<OrderResponse> ChangeStatus(int id, StatusRequest request)
    {
        var order = await orders.Get(id) ?? throw new ServiceException(404, "Заказ не найден");
        if (!Enum.IsDefined(request.Status)) throw new ServiceException(400, "Неизвестный статус");
        if (request.Status == order.Status) return Map(order);
        var allowed = order.Status switch {
            OrderStatus.New => request.Status is OrderStatus.Preparing or OrderStatus.Cancelled,
            OrderStatus.Preparing => request.Status is OrderStatus.Completed or OrderStatus.Cancelled,
            _ => false
        };
        if (!allowed) throw new ServiceException(409, "Недопустимый переход статуса заказа");
        order.Status = request.Status;
        await orders.Save();
        return Map(order);
    }
}
