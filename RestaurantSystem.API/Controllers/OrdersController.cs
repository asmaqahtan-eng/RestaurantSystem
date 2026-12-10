using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;

namespace RestaurantSystem.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager,Employee,Chef,Cashier")]
    public async Task<IActionResult> GetAll([FromQuery] OrderQueryDto query)
    {
        var result = await _orderService.GetPagedAsync(query);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Manager,Employee,Chef,Cashier")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _orderService.GetByIdAsync(id);

        if (order is null)
            return NotFound();

        return Ok(order);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager,Cashier,Employee")]
    public async Task<IActionResult> Create(CreateOrderDto dto)
    {
        // رقم الموظف يُؤخذ من التوكن وليس من الـ Body
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var created = await _orderService.CreateAsync(dto, userId.Value);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _orderService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    // قراءة رقم المستخدم من التوكن
    private int? GetCurrentUserId()
    {
        var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User.FindFirst("sub")?.Value;

        return int.TryParse(value, out var id) ? id : null;
    }
}