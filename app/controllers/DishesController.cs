using CateringLab.Schemas;
using CateringLab.Services;
using Microsoft.AspNetCore.Mvc;
namespace CateringLab.Controllers;
[ApiController, Route("api/dishes")]
public class DishesController(DishService service) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> All() => Ok(await service.All());
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) => Ok(await service.Get(id));
    [HttpPost] public async Task<IActionResult> Create(DishRequest request) { var dish = await service.Create(request); return CreatedAtAction(nameof(Get), new { id = dish.Id }, dish); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, DishRequest request) => Ok(await service.Update(id, request));
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { await service.Delete(id); return NoContent(); }
}
