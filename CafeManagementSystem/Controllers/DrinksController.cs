using CafeManagementSystem.DTOs;
using CafeManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class DrinksController : ControllerBase
{
    private readonly DrinkService _service;

    public DrinksController(DrinkService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _service.GetAllDrinksAsync());

    [HttpPost]
    public async Task<IActionResult> Add(DrinkDTO dto)
    {
        await _service.AddDrinkAsync(dto);
        return Ok("Drink added.");
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> Toggle(int id)
    {
        await _service.ToggleAvailabilityAsync(id);
        return Ok("Availability toggled.");
    }
}
