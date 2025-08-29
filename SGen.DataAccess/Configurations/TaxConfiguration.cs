using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Configurations
{
    public class TaxConfiguration : IEntityTypeConfiguration<Tax>
    {
        public void Configure(EntityTypeBuilder<Tax> entity)
        {
            entity.HasKey(e => new { e.TenantId, e.CompanyId, e.TaxId }).HasName("PK_taxs");

            entity.ToTable("tax");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.TaxId).HasColumnName("tax_id");

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(50).HasColumnName("Created_by")
                .IsUnicode(false);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime").HasColumnName("created_on");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.TaxTypeId).HasColumnName("tax_type_id");
            entity.Property(e => e.Name).HasMaxLength(50).HasColumnName("name");
            entity.Property(e => e.Rate).HasColumnType("decimal(6, 3)").HasColumnName("rate");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(50).HasColumnName("updated_by")
                .IsUnicode(false);
            entity.Property(e => e.UdatedOn).HasColumnType("datetime").HasColumnName("updated_on");

            entity.HasOne(d => d.TaxTypes).WithMany(p => p.Taxes)
                .HasForeignKey(d => new { d.TenantId, d.CompanyId, d.TaxTypeId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tax_tax_type");
        }
    }
}
