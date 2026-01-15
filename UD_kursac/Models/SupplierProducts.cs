using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace UD_kursac.Models
{
    public partial class SupplierProducts
    {
        [Key]
        [Column("SupplierProductID")]
        public int SupplierProductId { get; set; }
        [Column("SupplierID")]
        public int SupplierId { get; set; }
        [Column("ProductID")]
        public int ProductId { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal MinOrderQty { get; set; }
        public int LeadTimeDays { get; set; }
        [StringLength(300)]
        public string Note { get; set; }
        [Required]
        public bool? IsAvailable { get; set; }
        public DateTime LastUpdatedAt { get; set; }

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Products.SupplierProducts))]
        public virtual Products Product { get; set; }
        [ForeignKey(nameof(SupplierId))]
        [InverseProperty(nameof(Suppliers.SupplierProducts))]
        public virtual Suppliers Supplier { get; set; }
    }
}
