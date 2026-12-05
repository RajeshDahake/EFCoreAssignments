namespace Assignment3.QueryPerformanceOptimization.Contracts;

public class OrderDashboardDto
{
    public int OrderId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public int ItemCount { get; set; }

    public DateTime OrderDate { get; set; }
}