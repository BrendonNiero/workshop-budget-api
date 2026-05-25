namespace OficinaApi.Models;

public class Budget
{
    public int ClientId { get; set; }

    public int VehicleId { get; set; }

    public decimal TotalAmount { get; set; }

    public List<BudgetItem> Items { get; set; } = [];
}