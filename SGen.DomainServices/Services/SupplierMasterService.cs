using AutoMapper;
using Azure.Core;
using SGen.DataAccess.Interfaces;
using SGen.DomainServices.Interfaces;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;

namespace SGen.DomainServices.Services
{
    public class SupplierMasterService : ISupplierMasterService
    {
        private readonly IGenericRepository<SupplierMaster> _repository;
        private readonly ISupplierMasterRepository _supplierMasterRepository;
        private readonly IMapper _mapper;

        public SupplierMasterService(IGenericRepository<SupplierMaster> repository, ISupplierMasterRepository supplierMasterRepository, IMapper mapper)
        {
            _repository = repository;
            _supplierMasterRepository = supplierMasterRepository;
            _mapper = mapper;
        }

        public async Task<SupplierMasterDto> AddSupplierMasterAsync(SupplierMasterDto objModel)
        {
            //var entity = _mapper.Map<SupplierMaster>(objModel);
            //await _repository.AddAsync(entity);
            //return objModel;

            var result = await _supplierMasterRepository.AddSupplierMasterAsync(objModel);
            return _mapper.Map<SupplierMasterDto>(result);
        }

        public async Task<IEnumerable<SupplierMasterDto>> GetAllSupplierMasterAsync()
        {
            var result = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SupplierMasterDto>>(result);
        }
    }
}
