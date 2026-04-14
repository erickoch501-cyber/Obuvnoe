using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pgDataAccess.Models
{
    public class Product
    {
        [Key]
        [Column("article")]
        public string Article { get; set; } = "";

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("unit")]
        public string Unit { get; set; } = "";

        [Column("price")]
        public decimal Price { get; set; }

        [Column("category_id")]
        public int? CategoryId { get; set; }

        [Column("manufacturer_id")]
        public int? ManufacturerId { get; set; }

        [Column("supplier_id")]
        public int? SupplierId { get; set; }

        [Column("discount_percent")]
        public decimal DiscountPercent { get; set; }

        [Column("stock_quantity")]
        public int StockQuantity { get; set; }

        [Column("description")]
        public string Description { get; set; } = "";

        [Column("photo_path")]
        public string? PhotoPath { get; set; }

        [NotMapped]
        public string FullPhotoPath { get; set; } = "";

        [NotMapped]
        public decimal FinalPrice => Price - (Price * DiscountPercent / 100);

        [NotMapped]
        public bool IsOutOfStock => StockQuantity == 0;

        [NotMapped]
        public bool HasHighDiscount => DiscountPercent > 15;
    }
}