using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGen.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.DataAccess.Configurations
{
    public class TaxGroupIgstDetailConfiguration : IEntityTypeConfiguration<TaxGroupIgstDetail>
    {
        public void Configure(EntityTypeBuilder<TaxGroupIgstDetail> entity)
        {
            entity.HasKey(e => new { e.TenantId, e.CompanyId, e.Id });

            entity.ToTable("tax_group_igst_detail");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.CreatedBy).HasColumnName("created_by")
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime").HasColumnName("created_on");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.SerialNo).HasColumnName("serial_no");
            entity.Property(e => e.TaxId).HasColumnName("tax_id");
            entity.Property(e => e.TaxGroupId).HasColumnName("tax_group_id");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by")
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime").HasColumnName("updated_on");

            entity.HasOne(d => d.TaxGroups).WithMany(p => p.TaxGroupIgstDetails)
                .HasForeignKey(d => new { d.TenantId, d.CompanyId, d.TaxGroupId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tax_group_igst_detail_group");

            entity.HasOne(d => d.Taxs).WithMany(p => p.TaxGroupIgstDetails)
                .HasForeignKey(d => new { d.TenantId, d.CompanyId, d.TaxId })
                .HasConstraintName("FK_tax_group_igst_tax");
        }
    }
}
