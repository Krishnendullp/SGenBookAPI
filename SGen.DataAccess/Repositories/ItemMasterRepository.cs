using Microsoft.EntityFrameworkCore;
using SGen.DataAccess.Contexts;
using SGen.DataAccess.Interfaces;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;

namespace SGen.DataAccess.Repositories
{
    public class ItemMasterRepository : IItemMasterRepository
    {
        private readonly SGenDbContext _context;
        public ItemMasterRepository(SGenDbContext context)
        {
            this._context = context;
        }

        public async Task<ItemMaster> AddItemMasterAsync(ItemMasterDto objModel)
        {
            ItemMaster obj = new();
            try
            {
                // Generate next Item Id
                var getId = _context.ItemMasters
                    .Count(x => x.TenantId == objModel.TenantId
                             && x.CompanyId == objModel.CompanyId
                             && x.IsActive == true);

                var itemId = getId + 1;

                // Master (ItemMaster)
                obj = new ItemMaster
                {
                    TenantId = objModel.TenantId,
                    CompanyId = objModel.CompanyId,
                    ItemId = itemId,
                    UnitMappingId = objModel.UnitMappingId,
                    CategoryId = objModel.CategoryId,
                    TaxGroupId = objModel.TaxGroupId,
                    Name = objModel.Name,
                    HsnCode = objModel.HsnCode,
                    Rate = objModel.Rate,
                    GstPercent = objModel.GstPercent,
                    IsActive = objModel.IsActive ?? true,
                    CreatedBy = objModel.CreatedBy ?? "admin",
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = objModel.UpdatedBy,
                    UpdatedOn = objModel.UpdatedOn
                };

                // Save to DB
                _context.ItemMasters.Add(obj);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine(ex.Message);
            }

            return obj;

        }

        public async Task<IEnumerable<ItemMaster>> GetAllItemMasterAsync() =>
         await _context.ItemMasters.ToListAsync();

        public async Task<ItemMaster> GetItemMasterByIdAsAsync(int id)
        {
            return await _context.ItemMasters.FirstOrDefaultAsync(x => x.ItemId == id && x.IsActive == true);
        }

        //public async Task<IEnumerable<ItemMaster>> GetAllItemAsync()
        //{
        //    return await _context.ItemMasters
        //        .Include(i => i.ItemUnitMappings)
        //        .Include(i => i.PurchaseOrderDetails)
        //        .Include(i => i.StoreTransactions)
        //        .Include(i => i.TaxGroups)
        //        .Where(i => i.IsActive == true)
        //        .ToListAsync();
        //}

        public async Task<ItemMaster> UpdateItemMasterAsync(ItemMasterDto objModel)
        {
            try
            {
                // Find existing item
                var obj = await _context.ItemMasters
                    .FirstOrDefaultAsync(x => x.TenantId == objModel.TenantId
                                           && x.CompanyId == objModel.CompanyId
                                           && x.ItemId == objModel.ItemId
                                           && x.IsActive == true);

                if (obj == null)
                {
                    // Not found
                    return null;
                }

                // Update fields
                obj.UnitMappingId = objModel.UnitMappingId;
                obj.CategoryId = objModel.CategoryId;
                obj.TaxGroupId = objModel.TaxGroupId;
                obj.Name = objModel.Name;
                obj.HsnCode = objModel.HsnCode;
                obj.Rate = objModel.Rate;
                obj.GstPercent = objModel.GstPercent;
                obj.IsActive = objModel.IsActive ?? obj.IsActive;
                obj.UpdatedBy = objModel.UpdatedBy ?? "admin";
                obj.UpdatedOn = DateTime.UtcNow;

                // Save to DB
                _context.ItemMasters.Update(obj);
                await _context.SaveChangesAsync();

                return obj;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating ItemMaster: {ex.Message}");
                return null;
            }
        }
        public async Task<bool> DeleteItemMasterAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var po = await _context.ItemMasters
                    .FirstOrDefaultAsync(x => x.ItemId == id && x.IsActive == true);

                if (po == null)
                    return false;

                // 🔹 Soft delete Master
                po.IsActive = false;
                po.UpdatedBy = "admin";
                po.UpdatedOn = DateTime.UtcNow;

                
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
