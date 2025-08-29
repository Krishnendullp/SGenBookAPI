using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SGen.DataAccess.Interfaces;
using SGen.DataAccess.Repositories;
using SGen.DomainServices.Interfaces;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;

namespace SGen.DomainServices.Services
{
    public class ItemMasterService : IItemMasterService
    {
        private readonly IGenericRepository<ItemMaster> _repository;
        private readonly IItemMasterRepository _itemMasterRepository;
        private readonly IMapper _mapper;
        public ItemMasterService(IGenericRepository<ItemMaster> repository, IItemMasterRepository itemMasterRepository, IMapper mapper) 
        {
            _repository = repository;
            _itemMasterRepository = itemMasterRepository;
            _mapper = mapper;
        }

        public async Task<ItemMasterDto> AddItemMasterAsync(ItemMasterDto objModel)
        {
            var result = await _itemMasterRepository.AddItemMasterAsync(objModel);
            return _mapper.Map<ItemMasterDto>(result);
        }

        //public async Task<IEnumerable<ItemMasterDto>> GetAllItemAsync()
        //{
        //    var result = await _repository.GetAllAsync();
        //    return _mapper.Map<IEnumerable<ItemMasterDto>>(result);
        //}

        public async Task<IEnumerable<ItemMasterDto>> GetAllItemMasterAsync()
        {
            var items = await _repository.GetAllAsync(
                i => i.IsActive == true,
                include: query => query
                    .Include(i => i.ItemUnitMappings).ThenInclude(i => i.Units)
                    .Include(i => i.TaxGroups).ThenInclude(i => i.TaxGroupIgstDetails).ThenInclude(i => i.Taxs)
                    .Include(i => i.TaxGroups).ThenInclude(i => i.TaxGroupSgstDetails).ThenInclude(i => i.Taxs).Where(x => x.IsActive == true)
            );

            return _mapper.Map<IEnumerable<ItemMasterDto>>(items);
        }

        public async Task<ItemMasterDto> GetItemMasterByIdAsAsync(int id)
        {
            var result = await _itemMasterRepository.GetItemMasterByIdAsAsync(id);
            return _mapper.Map<ItemMasterDto>(result);
        }

        public async Task<ItemMasterDto> UpdateItemMasterAsync(ItemMasterDto objModel)
        {
            var result = await _itemMasterRepository.UpdateItemMasterAsync(objModel);
            return _mapper.Map<ItemMasterDto>(result);
        }

        public async Task<bool> DeleteItemMasterAsync(int id)
        {
            return await _itemMasterRepository.DeleteItemMasterAsync(id);
        }

    }
}
