using SGen.DataAccess.Contexts;
using SGen.DataAccess.Interfaces;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.DataAccess.Repositories
{
    public class SupplierMasterRepository : ISupplierMasterRepository
    {
        private readonly SGenDbContext _context;
        public SupplierMasterRepository(SGenDbContext context)
        {
            this._context = context;
        }
        public async Task<SupplierMaster> AddSupplierMasterAsync(SupplierMasterDto objModel)
        {
            SupplierMaster obj = new();
            try
            {
                // Generate next SupplierId
                var getId = _context.SupplierMasters
                    .Count(x => x.TenantId == objModel.TenantId
                             && x.CompanyId == objModel.CompanyId
                             && x.IsActive);

                var supplierId = getId + 1;

                // Master (SupplierMaster)
                obj = new SupplierMaster
                {
                    TenantId = objModel.TenantId,
                    CompanyId = objModel.CompanyId,
                    SupplierId = supplierId,
                    SupplierCode = objModel.SupplierCode ?? $"SUP-2025-00{supplierId}",
                    SupplierName = objModel.SupplierName,
                    ContactPerson = objModel.ContactPerson,
                    Phone = objModel.Phone,
                    Email = objModel.Email,
                    Address = objModel.Address,
                    City = objModel.City,
                    State = objModel.State,
                    Pincode = objModel.Pincode,
                    Country = objModel.Country,
                    GstNumber = objModel.GstNumber,
                    IsActive = objModel.IsActive,
                    CreatedBy = objModel.CreatedBy ?? "admin",
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = objModel.UpdatedBy,
                    UpdatedOn = objModel.UpdatedOn
                };

                // Save to DB
                _context.SupplierMasters.Add(obj);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Handle error properly
                Console.WriteLine($"Error while saving SupplierMaster: {ex.Message}");
            }
            return obj;
        }
    }
}
