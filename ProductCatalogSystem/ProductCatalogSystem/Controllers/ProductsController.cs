using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCatalogSystem.Data;

namespace ProductCatalogSystem.Controllers;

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

    //-----------------------------------
    // AsNoTracking
    //-----------------------------------

    [HttpGet]
    public async Task<IActionResult> GetCatalog()
    {
        var products =
            await _dbContext.Products
                .AsNoTracking()
                .ToListAsync();

        return Ok(products);
    }

    //-----------------------------------
    // Recycle Bin
    //-----------------------------------

    [HttpGet("recycle-bin")]
    public async Task<IActionResult> RecycleBin()
    {
        var deletedProducts =
            await _dbContext.Products
                .IgnoreQueryFilters()
                .Where(product =>
                    product.IsDeleted)
                .AsNoTracking()
                .ToListAsync();

        return Ok(deletedProducts);
    }

    //-----------------------------------
    // Bulk Update
    //-----------------------------------

    [HttpPut("discount")]
    public async Task<IActionResult> ApplyDiscount()
    {
        await _dbContext.Products
            .Where(product =>
                product.Category == "Electronics")
            .ExecuteUpdateAsync(update =>
                update.SetProperty(
                    product => product.Price,
                    product => product.Price * 0.90m));

        return Ok(
            "10 Percent Discount Applied");
    }
}