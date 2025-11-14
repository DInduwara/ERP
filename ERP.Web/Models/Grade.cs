using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Web.Models
{
    [Table("grade")]
    public class Grade
    {
        [Key]
        [Column("codeg", TypeName = "char(10)")]
        [Required, StringLength(10)]
        [Display(Name = "Grade Code")]
        public string Codeg { get; set; } = default!;

        [Column("nameg")]
        [Required, StringLength(100)]
        [Display(Name = "Grade Name")]
        public string Nameg { get; set; } = default!;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("row_version")]
        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
