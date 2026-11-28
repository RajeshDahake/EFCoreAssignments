using ECommerceOrderInventory.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceOrderInventory.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public ProductsController(
        ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> SoftDelete(
        int id)
    {
        var product =
            await _dbContext.Products
                .FirstOrDefaultAsync(x => x.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        product.IsDeleted = true;

        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products =
            await _dbContext.Products
                .ToListAsync();

        return Ok(products);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllProducts()
    {
        var products =
            await _dbContext.Products
                .IgnoreQueryFilters()
                .ToListAsync();

        return Ok(products);
    }
}