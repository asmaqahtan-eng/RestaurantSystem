using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;

namespace RestaurantSystem.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MenuItemsController : ControllerBase
{
    private readonly IMenuItemService _menuItemService;

    public MenuItemsController(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService;
    }
   
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,Employee,Chef,Cashier")]
    public async Task<IActionResult> GetAll([FromQuery] MenuItemQueryDto query)
    {
        var result = await _menuItemService.GetPagedAsync(query);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Manager,Employee,Chef,Cashier")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _menuItemService.GetByIdAsync(id);

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create(CreateMenuItemDto dto)
    {
        var created = await _menuItemService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, UpdateMenuItemDto dto)
    {
        var updated = await _menuItemService.UpdateAsync(id, dto);

        if (updated is null)
            return NotFound();

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _menuItemService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}