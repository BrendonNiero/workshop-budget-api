namespace OficinaApi.DTOs;

public class BudgetItemRequest
{
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}