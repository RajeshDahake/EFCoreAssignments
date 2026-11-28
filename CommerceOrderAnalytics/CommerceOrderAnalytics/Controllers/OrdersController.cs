
using CommerceOrderAnalytics.Services;
using CommerceOrderAnalytics.Data;
using CommerceOrderAnalytics.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CommerceOrderAnalytics.DTOs;

namespace CommerceOrderAnalytics.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderDataSeeder _seeder;
    private readonly ApplicationDbContext _context;

    public OrdersController(
        OrderDataSeeder seeder,
        ApplicationDbContext context)
    {
        _seeder = seeder;
        _context = context;
    }

    [HttpPost("seed")]
    public async Task<IActionResult> SeedOrders(
        [FromQuery] int count = 50000)
    {
        if (count < 1 || count > 100000)
        {
            return BadRequest(
                "Count must be between 1 and 100000.");
        }

        try
        {
            var totalRecords =
                await _seeder.SeedOrdersAsync(count);

            return Ok(new
            {
                Message = "Orders seeded successfully.",
                TotalRecords = totalRecords
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                Message = ex.Message
            });
        }
    }

    [HttpGet("slow-report")]
    public async Task<IActionResult> GetSlowReport()
    {
        var orders = await _context.Orders
            .Where(o => o.Status == OrderStatus.Completed)
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("optimized-report")]
    public async Task<IActionResult> GetOptimizedReport()
    {
        var orders = await _context.Orders
            .AsNoTracking()
            .Where(o => o.Status == OrderStatus.Completed)
            .Select(o => new OrderReportDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerName = o.CustomerName,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                OrderDate = o.OrderDate
            })
            .Take(100)
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("inspect-query")]
    public IActionResult InspectQuery()
    {
        var query = _context.Orders
            .AsNoTracking()
            .Where(o => o.Status == OrderStatus.Completed)
            .Select(o => new OrderReportDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerName = o.CustomerName,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                OrderDate = o.OrderDate
            });

        var sqlQuery = query.ToQueryString();

        Console.WriteLine(sqlQuery);

        return Ok(new { GeneratedSQL = sqlQuery });
    }

    [HttpPut("bulk-update")]
    public async Task<IActionResult> BulkUpdate()
    {
        var count = await _context.Orders
            .Where(o => o.Status == OrderStatus.Pending)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(o => o.Status, OrderStatus.Completed));

        return Ok(new { UpdatedRecords = count });
    }

    [HttpDelete("bulk-delete")]
    public async Task<IActionResult> BulkDelete()
    {
        var count = await _context.Orders
            .Where(o => o.Status == OrderStatus.Cancelled)
            .ExecuteDeleteAsync();

        return Ok(new { DeletedRecords = count });
    }
}
