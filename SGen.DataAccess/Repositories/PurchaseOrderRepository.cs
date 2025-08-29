using Microsoft.EntityFrameworkCore;
using SGen.DataAccess.Contexts;
using SGen.DataAccess.Interfaces;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;
using static System.Net.Mime.MediaTypeNames;


namespace SGen.DataAccess.Repositories
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly SGenDbContext _context;
        public PurchaseOrderRepository(SGenDbContext context)
        {
            this._context = context;
        }

        public async Task<PurchaseOrder> AddPurchaseOrderAsync(PurchaseOrderDto objModel)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Generate next PO Id (safe way)
                var poId = (await _context.PurchaseOrders
                    .Where(x => x.TenantId == objModel.TenantId && x.CompanyId == objModel.CompanyId)
                    .Select(x => x.PoId)
                    .ToListAsync())
                    .DefaultIfEmpty(0)
                    .Max() + 1;

                // Master (PurchaseOrder)
                var obj = new PurchaseOrder
                {
                    TenantId = objModel.TenantId,
                    CompanyId = objModel.CompanyId,
                    PoId = poId,
                    ProjectId = objModel.ProjectId,
                    SupplierId = objModel.SupplierId,
                    PoNo = $"PO-2025-00{poId}",
                    PoDate = objModel.PoDate ?? DateTime.UtcNow,
                    TotalAmount = objModel.TotalAmount,
                    TotalDiscount = objModel.TotalDiscount,
                    TotalTax = objModel.TotalTax,
                    NetAmount = objModel.NetAmount,
                    RoundOff = objModel.RoundOff,
                    Status = objModel.Status ?? "Pending",
                    Remarks = objModel.Remarks,
                    IsActive = true,
                    CreatedBy = objModel.CreatedBy ?? "admin",
                    CreatedOn = DateTime.UtcNow
                };

                _context.PurchaseOrders.Add(obj);
                await _context.SaveChangesAsync();

                // Detail (StoreTransactions)
                if (objModel.StoreTransactions != null && objModel.StoreTransactions.Any())
                {
                    foreach (var detail in objModel.StoreTransactions)
                    {
                        // Generate next StoreId (safe way)
                        var storeId = (await _context.StoreTransactions
                            .Where(x => x.TenantId == objModel.TenantId && x.CompanyId == objModel.CompanyId)
                            .Select(x => x.StoreId)
                            .ToListAsync())
                            .DefaultIfEmpty(0)
                            .Max() + 1;

                        var storeTransaction = new StoreTransaction
                        {
                            TenantId = objModel.TenantId,
                            CompanyId = objModel.CompanyId,
                            StoreId = storeId,
                            PoId = poId,
                            ItemId = detail.ItemId,
                            TaxGroupId = detail.TaxGroupId,
                            TransactionType = detail.TransactionType ?? "Purchase",
                            TransactionDate = detail.TransactionDate ?? DateTime.UtcNow,
                            Qty = detail.Qty ?? 0,
                            Price = detail.Price ?? 0,
                            Total = detail.Total ?? 0,
                            Remarks = detail.Remarks,
                            Is_Active = true,
                            CreatedBy = objModel.CreatedBy ?? "admin",
                            CreatedOn = DateTime.UtcNow
                        };

                        _context.StoreTransactions.Add(storeTransaction);
                        await _context.SaveChangesAsync();

                        // Child (StoreTransactionTaxes)
                        if (detail.StoreTransactionTaxes != null && detail.StoreTransactionTaxes.Any())
                        {
                            foreach (var tax in detail.StoreTransactionTaxes)
                            {
                                var storeTaxId = (await _context.StoreTransactionTaxes
                                    .Where(x => x.TenantId == objModel.TenantId && x.CompanyId == objModel.CompanyId)
                                    .Select(x => x.StoreTaxId)
                                    .ToListAsync())
                                    .DefaultIfEmpty(0)
                                    .Max() + 1;

                                var taxEntity = new StoreTransactionTax
                                {
                                    TenantId = objModel.TenantId,
                                    CompanyId = objModel.CompanyId,
                                    StoreTaxId = storeTaxId,
                                    StoreId = storeId,
                                    TaxId = tax.TaxId,
                                    TaxPercentage = tax.TaxPercentage,
                                    TaxAmount = tax.TaxAmount,
                                    IsActive = tax.IsActive,
                                    CreatedBy = objModel.CreatedBy ?? "admin",
                                    CreatedOn = DateTime.UtcNow
                                };

                                _context.StoreTransactionTaxes.Add(taxEntity);
                                await _context.SaveChangesAsync();
                            }

                            await _context.SaveChangesAsync();
                        }
                    }
                }

                await transaction.CommitAsync();
                return obj;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }



        public async Task<IEnumerable<PurchaseOrder>> GetAllPurchaseOrderAsync() =>
                                            await _context.PurchaseOrders.Include(x => x.ProjectMasters)
                                                    .Include(x => x.StoreTransactions)
                                                    .ThenInclude(x => x.ItemMaster)
                                                    .Include(x => x.StoreTransactions)
                                                    .ThenInclude(st => st.StoreTransactionTaxes)
                                                    .ThenInclude(st => st.Taxs).ToListAsync();

        public async Task<PurchaseOrder> GetPurchaseOrderByIdAsAsync(int id)
        {
            return await _context.PurchaseOrders
                            .Include(x => x.ProjectMasters)
                            .Include(x => x.SupplierMasters)
                            .Include(x => x.StoreTransactions)
                            .ThenInclude(st => st.ItemMaster)
                            .Include(x => x.StoreTransactions)
                            .ThenInclude(st => st.StoreTransactionTaxes)
                            .ThenInclude(st => st.Taxs)
                            .FirstOrDefaultAsync(x => x.PoId == id);
        }

        public async Task<PurchaseOrder?> UpdatePurchaseOrderAsync(PurchaseOrderDto objModel)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 🔹 Master (PurchaseOrder) find
                var obj = await _context.PurchaseOrders
                    .FirstOrDefaultAsync(x => x.TenantId == objModel.TenantId
                                           && x.CompanyId == objModel.CompanyId
                                           && x.PoId == objModel.PoId
                                           && x.IsActive == true);

                if (obj == null)
                    return null; // Not found

                // 🔹 Update Master fields
                obj.ProjectId = objModel.ProjectId;
                obj.SupplierId = objModel.SupplierId;
                obj.PoDate = objModel.PoDate ?? obj.PoDate;
                obj.TotalAmount = objModel.TotalAmount;
                obj.TotalDiscount = objModel.TotalDiscount;
                obj.TotalTax = objModel.TotalTax;
                obj.NetAmount = objModel.NetAmount;
                obj.RoundOff = objModel.RoundOff;
                obj.Status = objModel.Status ?? obj.Status;
                obj.Remarks = objModel.Remarks;
                obj.UpdatedBy = objModel.UpdatedBy ?? "admin";
                obj.UpdatedOn = DateTime.UtcNow;

                _context.PurchaseOrders.Update(obj);
                await _context.SaveChangesAsync();

                // 🔹 Existing store transactions (with taxes)
                var existingDetails = await _context.StoreTransactions
                    .Where(x => x.TenantId == objModel.TenantId
                             && x.CompanyId == objModel.CompanyId
                             && x.PoId == objModel.PoId)
                    .Include(x => x.StoreTransactionTaxes)
                    .ToListAsync();

                // --------------------
                // 🔹 Sync StoreTransactions
                // --------------------
                if (objModel.StoreTransactions != null && objModel.StoreTransactions.Any())
                {
                    foreach (var detail in objModel.StoreTransactions)
                    {
                        var existingDetail = existingDetails
                            .FirstOrDefault(d => d.StoreId == detail.StoreId);

                        if (existingDetail != null)
                        {
                            // ✅ Update existing
                            existingDetail.ItemId = detail.ItemId;
                            existingDetail.TaxGroupId = detail.TaxGroupId;
                            existingDetail.TransactionType = detail.TransactionType ?? existingDetail.TransactionType;
                            existingDetail.TransactionDate = detail.TransactionDate ?? existingDetail.TransactionDate;
                            existingDetail.Qty = detail.Qty ?? existingDetail.Qty;
                            existingDetail.Price = detail.Price ?? existingDetail.Price;
                            existingDetail.Total = detail.Total ?? existingDetail.Total;
                            existingDetail.Remarks = detail.Remarks;
                            existingDetail.Is_Active = true; // reactivate if inactive
                            existingDetail.UpdatedBy = objModel.UpdatedBy ?? "admin";
                            existingDetail.UpdatedOn = DateTime.UtcNow;

                            // ✅ Sync taxes
                            var existingTaxes = existingDetail.StoreTransactionTaxes.ToList();

                            foreach (var taxDto in detail.StoreTransactionTaxes ?? new List<StoreTransactionTaxDto>())
                            {
                                var existingTax = existingTaxes
                                    .FirstOrDefault(t => t.StoreTaxId == taxDto.StoreTaxId);

                                if (existingTax != null)
                                {
                                    // Update existing tax
                                    existingTax.TaxId = taxDto.TaxId;
                                    existingTax.TaxPercentage = taxDto.TaxPercentage;
                                    existingTax.TaxAmount = taxDto.TaxAmount;
                                    existingTax.IsActive = true; // reactivate
                                    existingTax.UpdatedBy = objModel.UpdatedBy ?? "admin";
                                    existingTax.UpdatedOn = DateTime.UtcNow;
                                }
                                else
                                {
                                    // Insert new tax
                                    var newStoreTaxId = (await _context.StoreTransactionTaxes
                                        .Where(x => x.TenantId == objModel.TenantId && x.CompanyId == objModel.CompanyId)
                                        .Select(x => x.StoreTaxId)
                                        .DefaultIfEmpty(0)
                                        .MaxAsync()) + 1;

                                    var newTax = new StoreTransactionTax
                                    {
                                        TenantId = objModel.TenantId,
                                        CompanyId = objModel.CompanyId,
                                        StoreTaxId = newStoreTaxId,
                                        StoreId = existingDetail.StoreId,
                                        TaxId = taxDto.TaxId,
                                        TaxPercentage = taxDto.TaxPercentage,
                                        TaxAmount = taxDto.TaxAmount,
                                        IsActive = true,
                                        CreatedBy = objModel.CreatedBy ?? "admin",
                                        CreatedOn = DateTime.UtcNow
                                    };

                                    _context.StoreTransactionTaxes.Add(newTax);
                                }
                            }

                            // ❌ Mark removed taxes as inactive instead of deleting
                            foreach (var oldTax in existingTaxes)
                            {
                                if (!(detail.StoreTransactionTaxes?.Any(t => t.StoreTaxId == oldTax.StoreTaxId) ?? false))
                                {
                                    oldTax.IsActive = false;
                                    oldTax.UpdatedBy = objModel.UpdatedBy ?? "admin";
                                    oldTax.UpdatedOn = DateTime.UtcNow;
                                }
                            }
                        }
                        else
                        {
                            // ✅ Insert new store transaction
                            var newStoreId = (await _context.StoreTransactions
                                .Where(x => x.TenantId == objModel.TenantId && x.CompanyId == objModel.CompanyId)
                                .Select(x => x.StoreId)
                                .DefaultIfEmpty(0)
                                .MaxAsync()) + 1;

                            var newDetail = new StoreTransaction
                            {
                                TenantId = objModel.TenantId,
                                CompanyId = objModel.CompanyId,
                                StoreId = newStoreId,
                                PoId = obj.PoId,
                                ItemId = detail.ItemId,
                                TaxGroupId = detail.TaxGroupId,
                                TransactionType = detail.TransactionType ?? "Purchase",
                                TransactionDate = detail.TransactionDate ?? DateTime.UtcNow,
                                Qty = detail.Qty ?? 0,
                                Price = detail.Price ?? 0,
                                Total = detail.Total ?? 0,
                                Remarks = detail.Remarks,
                                Is_Active = true,
                                CreatedBy = objModel.CreatedBy ?? "admin",
                                CreatedOn = DateTime.UtcNow
                            };

                            _context.StoreTransactions.Add(newDetail);
                            await _context.SaveChangesAsync();

                            // Insert new taxes
                            foreach (var taxDto in detail.StoreTransactionTaxes ?? new List<StoreTransactionTaxDto>())
                            {
                                var newStoreTaxId = (await _context.StoreTransactionTaxes
                                    .Where(x => x.TenantId == objModel.TenantId && x.CompanyId == objModel.CompanyId)
                                    .Select(x => x.StoreTaxId)
                                    .DefaultIfEmpty(0)
                                    .MaxAsync()) + 1;

                                var taxEntity = new StoreTransactionTax
                                {
                                    TenantId = objModel.TenantId,
                                    CompanyId = objModel.CompanyId,
                                    StoreTaxId = newStoreTaxId,
                                    StoreId = newDetail.StoreId,
                                    TaxId = taxDto.TaxId,
                                    TaxPercentage = taxDto.TaxPercentage,
                                    TaxAmount = taxDto.TaxAmount,
                                    IsActive = true,
                                    CreatedBy = objModel.CreatedBy ?? "admin",
                                    CreatedOn = DateTime.UtcNow
                                };

                                _context.StoreTransactionTaxes.Add(taxEntity);
                            }
                        }
                    }

                    // ❌ Mark removed details as inactive instead of deleting
                    foreach (var oldDetail in existingDetails)
                    {
                        if (!objModel.StoreTransactions.Any(d => d.StoreId == oldDetail.StoreId))
                        {
                            oldDetail.Is_Active = false;
                            oldDetail.UpdatedBy = objModel.UpdatedBy ?? "admin";
                            oldDetail.UpdatedOn = DateTime.UtcNow;
                        }
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return obj;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeletePurchaseOrderAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var po = await _context.PurchaseOrders
                    .FirstOrDefaultAsync(x => x.PoId == id && x.IsActive == true);

                if (po == null)
                    return false;

                // 🔹 Soft delete Master
                po.IsActive = false;
                po.UpdatedBy =  "admin";
                po.UpdatedOn = DateTime.UtcNow;

                // 🔹 Soft delete StoreTransactions + Taxes
                var details = await _context.StoreTransactions
                    .Where(x =>  x.PoId == id)
                    .Include(x => x.StoreTransactionTaxes)
                    .ToListAsync();

                foreach (var d in details)
                {
                    d.Is_Active = false;
                    d.UpdatedBy = "admin";
                    d.UpdatedOn = DateTime.UtcNow;

                    foreach (var tax in d.StoreTransactionTaxes)
                    {
                        tax.IsActive = false;
                        tax.UpdatedBy = "admin";
                        tax.UpdatedOn = DateTime.UtcNow;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
            return true;
        }
    }
}
