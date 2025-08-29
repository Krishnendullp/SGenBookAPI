using AutoMapper;
using SGen.DataAccess.Interfaces;
using SGen.DomainServices.Interfaces;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;


namespace SGen.DomainServices.Services
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly IPurchaseOrderRepository _repository;
        private readonly IMapper _mapper;
        public PurchaseOrderService(IPurchaseOrderRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PurchaseOrderDto> AddPurchaseOrderAsync(PurchaseOrderDto objModel)
        {
            var result = await _repository.AddPurchaseOrderAsync(objModel);
            return _mapper.Map<PurchaseOrderDto>(result);
        }

        public async Task<IEnumerable<PurchaseOrderDto>> GetAllPurchaseOrderAsync()
        {
            var result = await _repository.GetAllPurchaseOrderAsync();
            return _mapper.Map<IEnumerable<PurchaseOrderDto>>(result);
        }

        public async Task<PurchaseOrderDto> GetPurchaseOrderByIdAsAsync(int id)
        {
            var result = await _repository.GetPurchaseOrderByIdAsAsync(id);
            return _mapper.Map<PurchaseOrderDto>(result);
        }

        public async Task<PurchaseOrderDto> UpdatePurchaseOrderAsync(PurchaseOrderDto objModel)
        {
            var result = await _repository.UpdatePurchaseOrderAsync(objModel);
            return _mapper.Map<PurchaseOrderDto>(result);
        }

        public async Task<bool> DeletePurchaseOrderAsync(int id)
        {
            return await _repository.DeletePurchaseOrderAsync(id);
        }
    }
}
