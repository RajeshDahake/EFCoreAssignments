using Assignment4.DddBulkOperations.Contracts;
using Assignment4.DddBulkOperations.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Assignment4.DddBulkOperations.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(
        IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("archive")]
    public async Task<IActionResult> Archive(
        ArchiveOrdersRequest request)
    {
        var updatedCount =
            await _orderService
                .ArchiveOldOrdersAsync(
                    request.ArchiveBeforeDate);

        return Ok(
            $"{updatedCount} orders archived.");
    }
}