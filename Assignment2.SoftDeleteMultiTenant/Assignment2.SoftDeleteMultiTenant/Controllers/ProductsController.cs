using Assignment2.SoftDeleteMultiTenant.Contracts;
using Assignment2.SoftDeleteMultiTenant.Entities;
using Assignment2.SoftDeleteMultiTenant.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.SoftDeleteMultiTenant.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public ProductsController(
        ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(
        CreateProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            TenantId = 1
        };

        _dbContext.Products.Add(product);

        await _dbContext.SaveChangesAsync();

        return Ok(product);
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products =
            await _dbContext.Products.ToListAsync();

        return Ok(products);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(
        int id)
    {
        var product =
            await _dbContext.Products.FindAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        _dbContext.Products.Remove(product);

        await _dbContext.SaveChangesAsync();

        return Ok("Soft delete completed.");
    }

    [HttpGet("admin")]
    public async Task<IActionResult> GetAllProducts()
    {
        var products =
            await _dbContext.Products
                .IgnoreQueryFilters()
                .ToListAsync();

        return Ok(products);
    }
}