using System.ComponentModel.DataAnnotations;

namespace BIC_be.Dtos;

public class CartCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Invalid cart data.")]
    public int UserId { get; set; }
}
