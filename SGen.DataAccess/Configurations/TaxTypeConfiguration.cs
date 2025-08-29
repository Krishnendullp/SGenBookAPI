using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Configurations
{
    public class TaxTypeConfiguration : IEntityTypeConfiguration<TaxType>
    {
        public void Configure(EntityTypeBuilder<TaxType> entity)
        {
            entity.HasKey(e => new { e.TenantId, e.CompanyId, e.TaxTypeId }).HasName("PK_tax_types");

            entity.ToTable("tax_type");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.TaxTypeId).HasColumnName("tax_type_id");

            entity.Property(e => e.CreatedBy).HasColumnName("created_by")
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime").HasColumnName("created_on");
            entity.Property(e => e.IsActive).HasMaxLength(50).HasColumnName("is_active");
            entity.Property(e => e.TaxName).HasMaxLength(50).HasColumnName("tax_name");
            entity.Property(e => e.TaxRate).HasColumnType("decimal(6, 3)").HasColumnName("tax_rate");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by")
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime").HasColumnName("updated_on");
        }
    }
}
