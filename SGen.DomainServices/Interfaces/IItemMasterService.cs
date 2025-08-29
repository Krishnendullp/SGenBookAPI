using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.DomainServices.Interfaces
{
    public interface IItemMasterService
    {
        public Task<IEnumerable<ItemMasterDto>> GetAllItemMasterAsync();
        public Task<ItemMasterDto> GetItemMasterByIdAsAsync(int id);
        public Task<ItemMasterDto> AddItemMasterAsync(ItemMasterDto objModel);
        public Task<ItemMasterDto> UpdateItemMasterAsync(ItemMasterDto objModel);
        public Task<bool> DeleteItemMasterAsync(int id);
    }
}
