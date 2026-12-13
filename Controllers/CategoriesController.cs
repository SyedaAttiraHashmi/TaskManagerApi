using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers;

// Small controller that talks to the DbContext directly (fine for simple lookups).
[ApiController]
[Route("api/[controller]")]          // => /api/categories
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponseDto>>> GetAll(CancellationToken ct)
        => Ok(await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponseDto(c.Id, c.Name, c.Tasks.Count))
            .ToListAsync(ct));

    [HttpPost]
    public async Task<ActionResult<CategoryResponseDto>> Create(CreateCategoryDto dto, CancellationToken ct)
    {
        if (await _db.Categories.AnyAsync(c => c.Name == dto.Name, ct))
            return Conflict(new { message = $"Category '{dto.Name}' already exists." });

        var category = new Category { Name = dto.Name.Trim() };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetAll), new CategoryResponseDto(category.Id, category.Name, 0));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        int deleted = await _db.Categories.Where(c => c.Id == id).ExecuteDeleteAsync(ct);
        return deleted == 0 ? NotFound() : NoContent();
    }
}
