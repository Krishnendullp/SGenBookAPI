using Microsoft.EntityFrameworkCore;
using SGen.DataAccess.Interfaces;
using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Contexts
{
    public class SGenDbContext : DbContext , ISgenDbContext
    {
        public SGenDbContext(DbContextOptions<SGenDbContext> options): base(options)
        {
        }
        public DbSet<User> Users { get; set; }

        public virtual DbSet<ItemMaster> ItemMasters { get; set; }

        public virtual DbSet<ItemUnitMapping> ItemUnitMappings { get; set; }

        public virtual DbSet<ProjectMaster> ProjectMasters { get; set; }

        public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

        public virtual DbSet<SupplierMaster> SupplierMasters { get; set; }

        public virtual DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }

        public virtual DbSet<StoreTransaction> StoreTransactions { get; set; }

        public virtual DbSet<StoreTransactionTax> StoreTransactionTaxes { get; set; }

        public virtual DbSet<Tax> Taxes { get; set; }

        public virtual DbSet<TaxGroup> TaxGroups { get; set; }

        public virtual DbSet<TaxGroupIgstDetail> TaxGroupIgstDetails { get; set; }

        public virtual DbSet<TaxGroupSgstDetail> TaxGroupSgstDetails { get; set; }

        public virtual DbSet<TaxType> TaxTypes { get; set; }

        public virtual DbSet<Unit> Units { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SGenDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
            // Fluent API config (optional)
        }
    }

}
