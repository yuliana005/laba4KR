using System.ComponentModel.DataAnnotations;
using CateringLab.Models;
namespace CateringLab.Schemas;
public record DishRequest(
    [Required, StringLength(150, MinimumLength = 1)] string Name,
    [Required, StringLength(80, MinimumLength = 1)] string Category,
    [Range(0, 1000000)] decimal Price);
public record DishResponse(int Id, string Name, string Category, decimal Price);
public record OrderItemRequest([Range(1, int.MaxValue)] int DishId, [Range(1, 10000)] int Quantity);
public record OrderRequest([Required, MinLength(1), MaxLength(100)] List<OrderItemRequest> Items);
public record StatusRequest(OrderStatus Status);
public record OrderItemResponse(int DishId, string DishName, int Quantity, decimal UnitPrice, decimal Total);
public record OrderResponse(int Id, DateTime CreatedAtUtc, OrderStatus Status, List<OrderItemResponse> Items, decimal Total);

