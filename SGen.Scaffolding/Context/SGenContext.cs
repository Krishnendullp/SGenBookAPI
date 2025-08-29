using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SGen.Scaffolding.Models;

namespace SGen.Scaffolding.Context;

public partial class SGenContext : DbContext
{
    public SGenContext()
    {
    }

    public SGenContext(DbContextOptions<SGenContext> options)
        : base(options)
    {
    }

    public virtual DbSet<item_master> item_masters { get; set; }

    public virtual DbSet<item_unit_mapping> item_unit_mappings { get; set; }

    public virtual DbSet<project_master> project_masters { get; set; }

    public virtual DbSet<purchase_order> purchase_orders { get; set; }

    public virtual DbSet<purchase_order_detail> purchase_order_details { get; set; }

    public virtual DbSet<store_transaction> store_transactions { get; set; }

    public virtual DbSet<store_transaction_tax> store_transaction_taxes { get; set; }

    public virtual DbSet<supplier_master> supplier_masters { get; set; }

    public virtual DbSet<tax> taxes { get; set; }

    public virtual DbSet<tax_group> tax_groups { get; set; }

    public virtual DbSet<tax_group_igst_detail> tax_group_igst_details { get; set; }

    public virtual DbSet<tax_group_sgst_detail> tax_group_sgst_details { get; set; }

    public virtual DbSet<tax_type> tax_types { get; set; }

    public virtual DbSet<unit> units { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=SGen;User Id=sa;Password=P@ssw0rd;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<item_master>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.item_id });

            entity.ToTable("item_master");

            entity.Property(e => e.created_by)
                .HasMaxLength(100)
                .HasDefaultValue("");
            entity.Property(e => e.created_on)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.gst_percent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.hsn_code).HasMaxLength(20);
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.name).HasMaxLength(200);
            entity.Property(e => e.rate).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.updated_by).HasMaxLength(100);
            entity.Property(e => e.updated_on).HasColumnType("datetime");

            entity.HasOne(d => d.tax_group).WithMany(p => p.item_masters)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.tax_group_id })
                .HasConstraintName("FK_item_master_tax_group");

            entity.HasOne(d => d.item_unit_mapping).WithMany(p => p.item_masters)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.unit_mapping_id })
                .HasConstraintName("FK_item_master_unit_mapping");
        });

        modelBuilder.Entity<item_unit_mapping>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.unit_mapping_id }).HasName("PK_unit_mapping");

            entity.ToTable("item_unit_mapping");

            entity.Property(e => e.created_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.created_on).HasColumnType("datetime");
            entity.Property(e => e.updated_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.updated_on).HasColumnType("datetime");

            entity.HasOne(d => d.unit).WithMany(p => p.item_unit_mappings)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.unit_id })
                .HasConstraintName("FK_unit_mapping_to_unit");
        });

        modelBuilder.Entity<project_master>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.project_id });

            entity.ToTable("project_master");

            entity.Property(e => e.amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.created_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.created_on).HasColumnType("datetime");
            entity.Property(e => e.description).HasMaxLength(150);
            entity.Property(e => e.loa_no).HasMaxLength(50);
            entity.Property(e => e.name).HasMaxLength(50);
            entity.Property(e => e.updated_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.updated_on).HasColumnType("datetime");
        });

        modelBuilder.Entity<purchase_order>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.po_id });

            entity.ToTable("purchase_order");

            entity.Property(e => e.created_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.created_on).HasColumnType("datetime");
            entity.Property(e => e.net_amount).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.po_date).HasColumnType("datetime");
            entity.Property(e => e.po_no).HasMaxLength(50);
            entity.Property(e => e.remarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.round_off).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.total_amount).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.total_discount).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.total_tax).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.updated_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.updated_on).HasColumnType("datetime");

            entity.HasOne(d => d.project_master).WithMany(p => p.purchase_orders)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.project_id })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_po_order_project");

            entity.HasOne(d => d.supplier_master).WithMany(p => p.purchase_orders)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.supplier_id })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_purchase_order_supplier");
        });

        modelBuilder.Entity<purchase_order_detail>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.po_detail_id });

            entity.ToTable("purchase_order_detail");

            entity.Property(e => e.created_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.created_on).HasColumnType("datetime");
            entity.Property(e => e.gross_amount).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.net_amount).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.rate).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.remarks).HasMaxLength(50);
            entity.Property(e => e.updated_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.updated_on).HasColumnType("datetime");

            entity.HasOne(d => d.item_master).WithMany(p => p.purchase_order_details)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.item_id })
                .HasConstraintName("FK_purchase_order_detail_item");

            entity.HasOne(d => d.purchase_order).WithMany(p => p.purchase_order_details)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.po_id })
                .HasConstraintName("FK_po_order_detail");

            entity.HasOne(d => d.tax_group).WithMany(p => p.purchase_order_details)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.tax_group_id })
                .HasConstraintName("FK_po_detail_tax_group");
        });

        modelBuilder.Entity<store_transaction>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.store_id });

            entity.ToTable("store_transaction");

            entity.Property(e => e.created_by)
                .HasMaxLength(100)
                .HasDefaultValue("admin");
            entity.Property(e => e.created_on)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.remarks).HasMaxLength(50);
            entity.Property(e => e.total).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.transaction_date).HasColumnType("datetime");
            entity.Property(e => e.transaction_type).HasMaxLength(50);
            entity.Property(e => e.updated_by).HasMaxLength(100);
            entity.Property(e => e.updated_on).HasColumnType("datetime");

            entity.HasOne(d => d.item_master).WithMany(p => p.store_transactions)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.item_id })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_store_transaction_item_master");

            entity.HasOne(d => d.purchase_order).WithMany(p => p.store_transactions)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.po_id })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_store_transaction_purchase_order");

            entity.HasOne(d => d.tax_group).WithMany(p => p.store_transactions)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.tax_group_id })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_store_transaction_tax_group");
        });

        modelBuilder.Entity<store_transaction_tax>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.store_tax_id }).HasName("PK_store_transaction_tax_1");

            entity.ToTable("store_transaction_tax");

            entity.Property(e => e.created_by)
                .HasMaxLength(100)
                .HasDefaultValue("admin");
            entity.Property(e => e.created_on)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.tax_amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.tax_percentage).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.updated_by).HasMaxLength(100);
            entity.Property(e => e.updated_on).HasColumnType("datetime");

            entity.HasOne(d => d.store_transaction).WithMany(p => p.store_transaction_taxes)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.store_id })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_store_transaction_tax_store_transaction");

            entity.HasOne(d => d.tax).WithMany(p => p.store_transaction_taxes)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.tax_id })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_store_transaction_tax_tax");
        });

        modelBuilder.Entity<supplier_master>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.supplier_id });

            entity.ToTable("supplier_master");

            entity.Property(e => e.address).HasMaxLength(300);
            entity.Property(e => e.city).HasMaxLength(100);
            entity.Property(e => e.contact_person).HasMaxLength(100);
            entity.Property(e => e.country).HasMaxLength(100);
            entity.Property(e => e.created_by)
                .HasMaxLength(100)
                .HasDefaultValue("admin");
            entity.Property(e => e.created_on)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.email).HasMaxLength(100);
            entity.Property(e => e.gst_number).HasMaxLength(20);
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.pincode).HasMaxLength(10);
            entity.Property(e => e.state).HasMaxLength(100);
            entity.Property(e => e.supplier_code).HasMaxLength(50);
            entity.Property(e => e.supplier_name).HasMaxLength(200);
            entity.Property(e => e.updated_by).HasMaxLength(100);
            entity.Property(e => e.updated_on).HasColumnType("datetime");
        });

        modelBuilder.Entity<tax>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.tax_id }).HasName("PK_taxs");

            entity.ToTable("tax");

            entity.Property(e => e.created_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.created_on).HasColumnType("datetime");
            entity.Property(e => e.name).HasMaxLength(50);
            entity.Property(e => e.rate).HasColumnType("decimal(6, 3)");
            entity.Property(e => e.updated_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.updated_on).HasColumnType("datetime");

            entity.HasOne(d => d.tax_type).WithMany(p => p.taxes)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.tax_type_id })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tax_tax_type");
        });

        modelBuilder.Entity<tax_group>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.tax_group_id });

            entity.ToTable("tax_group");

            entity.Property(e => e.code).HasMaxLength(50);
            entity.Property(e => e.created_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.created_on).HasColumnType("datetime");
            entity.Property(e => e.description).HasMaxLength(50);
            entity.Property(e => e.updated_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.updated_on).HasColumnType("datetime");
        });

        modelBuilder.Entity<tax_group_igst_detail>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.id });

            entity.ToTable("tax_group_igst_detail");

            entity.Property(e => e.created_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.created_on).HasColumnType("datetime");
            entity.Property(e => e.updated_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.updated_on).HasColumnType("datetime");

            entity.HasOne(d => d.tax_group).WithMany(p => p.tax_group_igst_details)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.tax_group_id })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tax_group_igst_detail_group");

            entity.HasOne(d => d.tax).WithMany(p => p.tax_group_igst_details)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.tax_id })
                .HasConstraintName("FK_tax_group_igst_tax");
        });

        modelBuilder.Entity<tax_group_sgst_detail>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.id });

            entity.ToTable("tax_group_sgst_detail");

            entity.Property(e => e.created_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.created_on).HasColumnType("datetime");
            entity.Property(e => e.updated_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.updated_on).HasColumnType("datetime");

            entity.HasOne(d => d.tax_group).WithMany(p => p.tax_group_sgst_details)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.tax_group_id })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tax_group_sgst_detail_group");

            entity.HasOne(d => d.tax).WithMany(p => p.tax_group_sgst_details)
                .HasForeignKey(d => new { d.tenant_id, d.company_id, d.tax_id })
                .HasConstraintName("FK_tax_group_sgst_tax");
        });

        modelBuilder.Entity<tax_type>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.tax_type_id }).HasName("PK_tax_types");

            entity.ToTable("tax_type");

            entity.Property(e => e.created_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.created_on).HasColumnType("datetime");
            entity.Property(e => e.tax_name).HasMaxLength(50);
            entity.Property(e => e.tax_rate).HasColumnType("decimal(6, 3)");
            entity.Property(e => e.updated_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.updated_on).HasColumnType("datetime");
        });

        modelBuilder.Entity<unit>(entity =>
        {
            entity.HasKey(e => new { e.tenant_id, e.company_id, e.unit_id });

            entity.ToTable("unit");

            entity.Property(e => e.conversion_value).HasColumnType("decimal(6, 3)");
            entity.Property(e => e.created_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.created_on).HasColumnType("datetime");
            entity.Property(e => e.description).HasMaxLength(100);
            entity.Property(e => e.unit_name).HasMaxLength(50);
            entity.Property(e => e.updated_by)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.updated_on).HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
