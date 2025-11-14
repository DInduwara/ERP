using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Web.Models
{
    [Table("brand")]
    public class Brand
    {
        [Key]
        [Column("codeb", TypeName = "char(10)")]
        [Required, StringLength(10)]
        [Display(Name = "Brand Code")]
        public string Codeb { get; set; } = default!;

        [Column("nameb")]
        [Required, StringLength(100)]
        [Display(Name = "Brand Name")]
        public string Nameb { get; set; } = default!;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("row_version")]
        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
