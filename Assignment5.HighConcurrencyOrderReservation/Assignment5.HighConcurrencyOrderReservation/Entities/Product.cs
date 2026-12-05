using System.ComponentModel.DataAnnotations;

namespace Assignment5.HighConcurrencyOrderReservation.Entities;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int AvailableQuantity { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = default!;
}