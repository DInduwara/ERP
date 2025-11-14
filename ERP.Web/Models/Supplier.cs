using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Web.Models
{
    [Table("supplier")]
    public class Supplier
    {
        [Key]
        [Column("codev", TypeName = "char(10)")]
        [Required, StringLength(10)]
        [Display(Name = "Vendor Code")]
        public string Codev { get; set; } = default!;

        [Column("namev")]
        [Required, StringLength(100)]
        [Display(Name = "Vendor Name")]
        public string Namev { get; set; } = default!;

        [Column("add1v")]
        [StringLength(200)]
        [Display(Name = "Address Line 1")]
        public string? Add1v { get; set; }

        [Column("addv")]
        [StringLength(200)]
        [Display(Name = "Address Line 2")]
        public string? Addv { get; set; }

        [Column("cityv")]
        [StringLength(50)]
        [Display(Name = "City")]
        public string? Cityv { get; set; }

        [Column("statev")]
        [StringLength(50)]
        [Display(Name = "State")]
        public string? Statev { get; set; }

        [Column("countryv")]
        [StringLength(50)]
        [Display(Name = "Country")]
        public string? Countryv { get; set; }

        [Column("phonev")]
        [StringLength(20)]
        [Phone]
        [Display(Name = "Phone")]
        public string? Phonev { get; set; }

        [Column("mobilev")]
        [StringLength(20)]
        [Phone]
        [Display(Name = "Mobile")]
        public string? Mobilev { get; set; }

        [Column("faxv")]
        [StringLength(20)]
        [Display(Name = "Fax")]
        public string? Faxv { get; set; }

        [Column("commentsv")]
        [StringLength(500)]
        [Display(Name = "Comments")]
        public string? Commentsv { get; set; }

        [Column("created_at")]
        [Display(Name = "Created (UTC)")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        [Display(Name = "Updated (UTC)")]
        public DateTime? UpdatedAt { get; set; }

        [Column("row_version")]
        [Timestamp] // SQL rowversion / concurrency token
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
