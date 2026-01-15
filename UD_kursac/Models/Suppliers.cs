using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace UD_kursac.Models
{
    public partial class Suppliers
    {
        public Suppliers()
        {
            SupplierProducts = new HashSet<SupplierProducts>();
        }

        [Key]
        [Column("SupplierID")]
        public int SupplierId { get; set; }
        [Required]
        [StringLength(200)]
        public string Name { get; set; }
        [StringLength(50)]
        public string Phone { get; set; }
        [StringLength(200)]
        public string Email { get; set; }
        [StringLength(300)]
        public string Address { get; set; }
        [Required]
        public bool? IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        [InverseProperty("Supplier")]
        public virtual ICollection<SupplierProducts> SupplierProducts { get; set; }
    }
}
