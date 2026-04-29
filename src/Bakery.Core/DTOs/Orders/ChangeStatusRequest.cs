namespace Bakery.Core.DTOs.Orders;

using System.ComponentModel.DataAnnotations;

public class ChangeStatusRequest
{
    [Required, MaxLength(20)] public string NewStatus { get; set; } = default!;
}