using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Interfaces
{
    public interface ISupplierMasterRepository
    {
        public Task<SupplierMaster> AddSupplierMasterAsync(SupplierMasterDto objModel);
    }
}
