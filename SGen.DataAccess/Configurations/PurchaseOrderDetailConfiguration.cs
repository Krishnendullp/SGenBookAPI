using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Configurations
{
    public class PurchaseOrderDetailConfiguration : IEntityTypeConfiguration<PurchaseOrderDetail>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrderDetail> entity)
        {
            entity.HasKey(e => new { e.TenantId, e.CompanyId, e.PoDetailId });

            entity.ToTable("purchase_order_detail");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.PoDetailId).HasColumnName("po_detail_id");


            entity.Property(e => e.CreatedBy).HasColumnName("created_by")
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime").HasColumnName("created_on");
            entity.Property(e => e.GrossAmount).HasColumnType("decimal(8, 2)").HasColumnName("gross_amount");
            entity.Property(e => e.NetAmount).HasColumnType("decimal(8, 2)").HasColumnName("net_amount");
            entity.Property(e => e.Rate).HasColumnType("decimal(6, 2)").HasColumnName("rate");
            entity.Property(e => e.Remarks).HasMaxLength(50).HasColumnName("remarks");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by")
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime").HasColumnName("updated_on");

            entity.HasOne(d => d.ItemMasters).WithMany(p => p.PurchaseOrderDetails)
                .HasForeignKey(d => new { d.TenantId, d.CompanyId, d.ItemId })
                .HasConstraintName("FK_purchase_order_detail_item");

            entity.HasOne(d => d.PurchaseOrders).WithMany(p => p.PurchaseOrderDetails)
                .HasForeignKey(d => new { d.TenantId, d.CompanyId, d.PoId })
                .HasConstraintName("FK_po_order_detail");

            entity.HasOne(d => d.TaxGroups).WithMany(p => p.purchaseOrderDetails)
                .HasForeignKey(d => new { d.TenantId, d.CompanyId, d.TaxGroupId })
                .HasConstraintName("FK_po_detail_tax_group"); ;
        }
    }
}
