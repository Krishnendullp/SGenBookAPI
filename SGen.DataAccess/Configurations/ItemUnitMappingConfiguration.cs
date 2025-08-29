using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGen.Models.Entities;
using System;

namespace SGen.DataAccess.Configurations
{
    public class ItemUnitMappingConfiguration : IEntityTypeConfiguration<ItemUnitMapping>
    {
        public void Configure(EntityTypeBuilder<ItemUnitMapping> entity)
        {
            entity.HasKey(e => new { e.TenantId, e.CompanyId, e.UnitMappingId }).HasName("PK_unit_mapping");

            entity.ToTable("item_unit_mapping");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.UnitMappingId).HasColumnName("unit_mapping_id");

            entity.Property(e => e.CreatedBy).HasColumnName("created_by")
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime").HasColumnName("created_on");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.IsDefault).HasColumnName("is_default");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by")
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime").HasColumnName("updated_on");

            entity.HasOne(d => d.Units).WithMany(p => p.ItemUnitMappings)
                .HasForeignKey(d => new { d.TenantId, d.CompanyId, d.UnitId })
                .HasConstraintName("FK_unit_mapping_to_unit");
        }
    }
}
