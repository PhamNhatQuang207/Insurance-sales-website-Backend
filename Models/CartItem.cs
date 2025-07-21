using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MyInsuranceApi.Models
{
    [Table("CartItems", Schema = "dbo")]
    public class CartItem
    {
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int CartItemId { get; set; }
        [Column("CartId")]
        public int CartId { get; set; } 
        [Column("time_create")] 
        public DateTime TimeCreate { get; set; } = DateTime.Now; 

        [Column("product_id")]
        public int ProductId { get; set; }

        [Required]
        [StringLength(50)] 
        [Column("product_name")]
        public string ProductName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 2)")] 
        public decimal Price { get; set; }

        [Required]
        [StringLength(50)]
        [Column("buyer_name")]
        public string BuyerName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("buyer_id")]
        public string BuyerId { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("buyer_email")]
        public string BuyerEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("buyer_phone")]
        public string BuyerPhone { get; set; } = string.Empty;

        [StringLength(255)] 
        [Column("buyer_address")]
        public string? BuyerAddress { get; set; } 

        [Column("buyer_note")] 
        public string? BuyerNote { get; set; }

        [Required]
        [StringLength(50)] 
        [Column("receiver_name")]
        public string ReceiverName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)] 
        [Column("receiver_address")]
        public string ReceiverAddress { get; set; } = string.Empty;

        [Column("receiver_note")] 
        public string? ReceiverNote { get; set; }

        [Required]
        [StringLength(50)] 
        [Column("payment_status")]
        public string PaymentStatus { get; set; } = "Pending";
    }
}