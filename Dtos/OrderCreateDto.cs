using System;
using System.ComponentModel.DataAnnotations;
namespace BIC_be.Dtos;

public class OrderCreateDto
{
    [Required]
    public int ProductId { get; set; }
    [Required]
    [StringLength(255)]
    public string ProductName { get; set; } = string.Empty;
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }
    [Required(ErrorMessage = "Tên người mua là bắt buộc.")]
        [StringLength(50, ErrorMessage = "Tên người mua không được vượt quá 50 ký tự.")]
        public string BuyerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số CMND/CCCD/Hộ chiếu là bắt buộc.")]
        [StringLength(50, ErrorMessage = "Số CMND/CCCD/Hộ chiếu không được vượt quá 50 ký tự.")]
        public string BuyerId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email là bắt buộc.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [StringLength(50, ErrorMessage = "Email không được vượt quá 50 ký tự.")]
        public string BuyerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại là bắt buộc.")]
        [StringLength(50, ErrorMessage = "Số điện thoại không được vượt quá 50 ký tự.")]
        [Phone(ErrorMessage = "Số điện thoại không đúng định dạng.")] 
        public string BuyerPhone { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Địa chỉ người mua không được vượt quá 255 ký tự.")]
        public string? BuyerAddress { get; set; }

        [StringLength(int.MaxValue, ErrorMessage = "Ghi chú người mua quá dài.")] 
        public string? BuyerNote { get; set; }

        [Required(ErrorMessage = "Tên người nhận là bắt buộc.")]
        [StringLength(50, ErrorMessage = "Tên người nhận không được vượt quá 50 ký tự.")]
        public string ReceiverName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Địa chỉ người nhận là bắt buộc.")]
        [StringLength(255, ErrorMessage = "Địa chỉ người nhận không được vượt quá 255 ký tự.")]
        public string ReceiverAddress { get; set; } = string.Empty;

        [StringLength(int.MaxValue, ErrorMessage = "Ghi chú người nhận quá dài.")]
        public string? ReceiverNote { get; set; }
        [Required(ErrorMessage = "Bạn phải đồng ý với các điều khoản và điều kiện.")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "Bạn phải đồng ý với các điều khoản và điều kiện.")]
        public bool AgreedToTerms { get; set; }
}
