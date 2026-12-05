using Assignment5.HighConcurrencyOrderReservation.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment5.HighConcurrencyOrderReservation.Controllers;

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

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var products =
            await _dbContext.Products
                .AsNoTracking()
                .ToListAsync();

        return Ok(products);
    }
}