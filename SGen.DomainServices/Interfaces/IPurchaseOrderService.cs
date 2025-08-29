using SGen.Models.DTOs;
using SGen.Models.Entities;


namespace SGen.DomainServices.Interfaces
{
    public interface IPurchaseOrderService
    {
        public Task<IEnumerable<PurchaseOrderDto>> GetAllPurchaseOrderAsync();
        public Task<PurchaseOrderDto> GetPurchaseOrderByIdAsAsync(int id);
        public Task<PurchaseOrderDto> AddPurchaseOrderAsync(PurchaseOrderDto objModel);
        public Task<PurchaseOrderDto> UpdatePurchaseOrderAsync(PurchaseOrderDto objModel);
        public Task<bool> DeletePurchaseOrderAsync(int id);
    }
}
