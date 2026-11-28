using ECommerceOrderInventory.DTOs;

namespace ECommerceOrderInventory.Services;

public interface IOrderService
{
    Task<string> CheckoutAsync(
        CheckoutRequestDto request);
}