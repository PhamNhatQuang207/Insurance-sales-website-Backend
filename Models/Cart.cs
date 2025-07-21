using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MyInsuranceApi.Models;
namespace MyInsuranceApi.Models
{
    [Table("mybic_cart", Schema = "dbo")]
    public class Cart
    {
        [Key]
        [Column("CartId")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CartId { get; set; }

        [Column("UserId")]
        public int UserId { get; set; } // Foreign key to User

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } // Date when the cart item was created

        [Column("LastModifiedAt")]
        public DateTime? LastModifiedAt { get; set; } // Date when the cart item was last updated

        public List<CartItem> Items { get; set; } = new List<CartItem>();
    }
}