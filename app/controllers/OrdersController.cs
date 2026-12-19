using CateringLab.Schemas;
using CateringLab.Services;
using Microsoft.AspNetCore.Mvc;
namespace CateringLab.Controllers;
[ApiController, Route("api/orders")]
public class OrdersController(OrderService service) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> All() => Ok(await service.All());
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) => Ok(await service.Get(id));
    [HttpPost] public async Task<IActionResult> Create(OrderRequest request) { var order = await service.Create(request); return CreatedAtAction(nameof(Get), new { id = order.Id }, order); }
    [HttpPatch("{id:int}/status")] public async Task<IActionResult> Status(int id, StatusRequest request) => Ok(await service.ChangeStatus(id, request));
}
