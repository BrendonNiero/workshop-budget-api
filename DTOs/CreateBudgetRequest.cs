namespace OficinaApi.DTOs;

public class CreateBudgetRequest
{
    public int ClientId { get; set; }

    public int VehicleId { get; set; }

    public List<BudgetItemRequest> Items { get; set; } = [];
}