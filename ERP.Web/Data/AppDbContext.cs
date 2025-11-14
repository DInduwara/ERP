using System;
using System.Threading;
using System.Threading.Tasks;
using ERP.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Web.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Brand> Brands => Set<Brand>();
        public DbSet<Grade> Grades => Set<Grade>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // =========================
            // SUPPLIER
            // =========================
            modelBuilder.Entity<Supplier>(e =>
            {
                e.ToTable("supplier");

                // Keys + Indexes
                e.HasKey(x => x.Codev).HasName("PK_supplier");
                // Unique on code per requirement (redundant with PK but explicitly added)
                e.HasIndex(x => x.Codev).IsUnique().HasDatabaseName("UQ_supplier_codev");
                e.HasIndex(x => x.Namev).HasDatabaseName("IX_supplier_namev");

                // Exact column shapes
                e.Property(x => x.Codev)
                    .HasColumnName("codev")
                    .HasColumnType("char(10)")
                    .IsUnicode(false);

                e.Property(x => x.Namev)
                    .HasColumnName("namev")
                    .HasMaxLength(100)
                    .IsUnicode(true)
                    .IsRequired();

                e.Property(x => x.Add1v).HasColumnName("add1v").HasMaxLength(200).IsUnicode(true);
                e.Property(x => x.Addv).HasColumnName("addv").HasMaxLength(200).IsUnicode(true);
                e.Property(x => x.Cityv).HasColumnName("cityv").HasMaxLength(50).IsUnicode(true);
                e.Property(x => x.Statev).HasColumnName("statev").HasMaxLength(50).IsUnicode(true);
                e.Property(x => x.Countryv).HasColumnName("countryv").HasMaxLength(50).IsUnicode(true);
                e.Property(x => x.Phonev).HasColumnName("phonev").HasMaxLength(20).IsUnicode(true);
                e.Property(x => x.Mobilev).HasColumnName("mobilev").HasMaxLength(20).IsUnicode(true);
                e.Property(x => x.Faxv).HasColumnName("faxv").HasMaxLength(20).IsUnicode(true);
                e.Property(x => x.Commentsv).HasColumnName("commentsv").HasMaxLength(500).IsUnicode(true);

                // Timestamps
                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("getutcdate()")
                    .ValueGeneratedOnAdd(); // DB fills on insert

                e.Property(x => x.UpdatedAt)
                    .HasColumnName("updated_at");

                // Concurrency (rowversion)
                e.Property(x => x.RowVersion)
                    .HasColumnName("row_version")
                    .IsRowVersion()
                    .IsConcurrencyToken();
            });

            // =========================
            // BRAND
            // =========================
            modelBuilder.Entity<Brand>(e =>
            {
                e.ToTable("brand");

                e.HasKey(x => x.Codeb).HasName("PK_brand");
                e.HasIndex(x => x.Codeb).IsUnique().HasDatabaseName("UQ_brand_codeb");
                e.HasIndex(x => x.Nameb).HasDatabaseName("IX_brand_nameb");

                e.Property(x => x.Codeb)
                    .HasColumnName("codeb")
                    .HasColumnType("char(10)")
                    .IsUnicode(false);

                e.Property(x => x.Nameb)
                    .HasColumnName("nameb")
                    .HasMaxLength(100)
                    .IsUnicode(true)
                    .IsRequired();

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("getutcdate()")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.UpdatedAt)
                    .HasColumnName("updated_at");

                e.Property(x => x.RowVersion)
                    .HasColumnName("row_version")
                    .IsRowVersion()
                    .IsConcurrencyToken();
            });

            // =========================
            // GRADE
            // =========================
            modelBuilder.Entity<Grade>(e =>
            {
                e.ToTable("grade");

                e.HasKey(x => x.Codeg).HasName("PK_grade");
                e.HasIndex(x => x.Codeg).IsUnique().HasDatabaseName("UQ_grade_codeg");
                e.HasIndex(x => x.Nameg).HasDatabaseName("IX_grade_nameg");

                e.Property(x => x.Codeg)
                    .HasColumnName("codeg")
                    .HasColumnType("char(10)")
                    .IsUnicode(false);

                e.Property(x => x.Nameg)
                    .HasColumnName("nameg")
                    .HasMaxLength(100)
                    .IsUnicode(true)
                    .IsRequired();

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("getutcdate()")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.UpdatedAt)
                    .HasColumnName("updated_at");

                e.Property(x => x.RowVersion)
                    .HasColumnName("row_version")
                    .IsRowVersion()
                    .IsConcurrencyToken();
            });

            // =========================
            // Deterministic Seed Data
            // (Do NOT use DateTime.UtcNow/Guid.NewGuid here)
            // Codes must be exactly 10 chars for CHAR(10)
            // =========================
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { Codev = "SUPP000001", Namev = "Acme Supplies",   Cityv = "Colombo", Countryv = "Sri Lanka" },
                new Supplier { Codev = "SUPP000002", Namev = "Global Traders",  Cityv = "Kandy",   Countryv = "Sri Lanka" },
                new Supplier { Codev = "SUPP000003", Namev = "Island Imports",  Cityv = "Galle",   Countryv = "Sri Lanka" }
            );

            modelBuilder.Entity<Brand>().HasData(
                new Brand { Codeb = "BRAND00001", Nameb = "Contoso"  },
                new Brand { Codeb = "BRAND00002", Nameb = "Fabrikam" }
            );

            modelBuilder.Entity<Grade>().HasData(
                new Grade { Codeg = "GRADE00001", Nameg = "Premium"  },
                new Grade { Codeg = "GRADE00002", Nameg = "Standard" }
            );
        }

        // Auto-maintain UpdatedAt on modifications
        public override int SaveChanges()
        {
            TouchUpdatedAt();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            TouchUpdatedAt();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void TouchUpdatedAt()
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Modified)
                {
                    switch (entry.Entity)
                    {
                        case Supplier s:
                            s.UpdatedAt = now;
                            break;
                        case Brand b:
                            b.UpdatedAt = now;
                            break;
                        case Grade g:
                            g.UpdatedAt = now;
                            break;
                    }
                }
            }
        }
    }
}
