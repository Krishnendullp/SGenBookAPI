using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Interfaces
{
    public interface IPurchaseOrderRepository
    {
        public Task<IEnumerable<PurchaseOrder>> GetAllPurchaseOrderAsync();
        public Task<PurchaseOrder> GetPurchaseOrderByIdAsAsync(int id);
        public Task<PurchaseOrder> AddPurchaseOrderAsync(PurchaseOrderDto objModel);
        public Task<PurchaseOrder> UpdatePurchaseOrderAsync(PurchaseOrderDto objModel);
        public Task<bool> DeletePurchaseOrderAsync(int id);
    }
}
