using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Configurations
{
    public class StoreTransactionConfiguration : IEntityTypeConfiguration<StoreTransaction>
    {
        public void Configure(EntityTypeBuilder<StoreTransaction> entity)
        {
            entity.HasKey(e => new { e.TenantId, e.CompanyId, e.StoreId });

            entity.ToTable("store_transaction");

            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.StoreId).HasColumnName("store_id");

            entity.Property(e => e.CreatedBy).HasColumnName("created_by")
                .HasMaxLength(100)
                .HasDefaultValue("admin");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on")
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Is_Active).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)").HasColumnName("price");
            entity.Property(e => e.PoId).HasColumnName("po_id");
            entity.Property(e => e.Remarks).HasMaxLength(50).HasColumnName("remarks");
            entity.Property(e => e.Total).HasColumnType("decimal(18, 2)").HasColumnName("total");
            entity.Property(e => e.TaxGroupId).HasColumnName("tax_group_id");
            entity.Property(e => e.TransactionDate).HasColumnType("datetime").HasColumnName("transaction_date");
            entity.Property(e => e.TransactionType).HasMaxLength(50).HasColumnName("transaction_type");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime").HasColumnName("updated_on");

            entity.HasOne(d => d.ItemMaster).WithMany(p => p.StoreTransactions)
                .HasForeignKey(d => new { d.TenantId, d.CompanyId, d.ItemId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_store_transaction_item_master");

            entity.HasOne(d => d.PurchaseOrder).WithMany(p => p.StoreTransactions)
                .HasForeignKey(d => new { d.TenantId, d.CompanyId, d.PoId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_store_transaction_purchase_order");

            entity.HasOne(d => d.TaxGroup).WithMany(p => p.StoreTransactions)
                .HasForeignKey(d => new { d.TenantId, d.CompanyId, d.TaxGroupId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_store_transaction_tax_group");
        }
    }
}
