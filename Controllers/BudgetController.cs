using Microsoft.AspNetCore.Mvc;
using OficinaApi.DTOs;
using OficinaApi.Models;

namespace WorkshopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BudgetController : ControllerBase
{
    [HttpPost]
    public IActionResult Create(
        [FromBody] CreateBudgetRequest request)
    {
        // Validate ClientId
        if (request.ClientId <= 0)
        {
            return BadRequest(new
            {
                error = "clientId is required."
            });
        }

        // Validate VehicleId
        if (request.VehicleId <= 0)
        {
            return BadRequest(new
            {
                error = "vehicleId is required."
            });
        }

        // Validate items
        if (request.Items is null || request.Items.Count == 0)
        {
            return BadRequest(new
            {
                error = "The budget must contain at least one item."
            });
        }

        foreach (var item in request.Items)
        {
            if (string.IsNullOrWhiteSpace(item.Description))
            {
                return BadRequest(new
                {
                    error = "Item description is required."
                });
            }

            if (item.Quantity <= 0)
            {
                return BadRequest(new
                {
                    error = "Quantity must be greater than zero."
                });
            }

            if (item.UnitPrice <= 0)
            {
                return BadRequest(new
                {
                    error = "Unit price must be greater than zero."
                });
            }
        }

        // Create entity
        var budget = new Budget
        {
            ClientId = request.ClientId,
            VehicleId = request.VehicleId,
            Items = request.Items.Select(x => new BudgetItem
            {
                Description = x.Description,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice
            }).ToList()
        };

        // Calculate total
        budget.TotalAmount =
            budget.Items.Sum(x => x.TotalPrice);

        return Ok(new
        {
            message = "Budget created successfully.",
            totalAmount = budget.TotalAmount,
            data = budget
        });
    }
}