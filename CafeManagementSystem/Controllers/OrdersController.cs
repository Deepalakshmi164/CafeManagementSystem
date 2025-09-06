using CafeManagementSystem.DTOs;
using CafeManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _service;

    public OrdersController(OrderService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create(OrderDTO dto)
    {
        await _service.CreateOrderAsync(dto);
        return Ok("Order placed.");
    }

    [HttpPut("{id}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        await _service.CompleteOrderAsync(id);
        return Ok("Order completed.");
    }

    [HttpGet("active")]
    public async Task<IActionResult> Active() => Ok(await _service.GetActiveOrdersAsync());

    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        await _service.CancelOrderAsync(id);
        return Ok("Order cancelled.");
    }
}
