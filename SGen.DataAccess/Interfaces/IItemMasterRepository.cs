using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Interfaces
{
    public interface IItemMasterRepository
    {
        public Task<IEnumerable<ItemMaster>> GetAllItemMasterAsync();
        public Task<ItemMaster> GetItemMasterByIdAsAsync(int id);
        public Task<ItemMaster> AddItemMasterAsync(ItemMasterDto objModel);
        public Task<ItemMaster> UpdateItemMasterAsync(ItemMasterDto objModel);
        public Task<bool> DeleteItemMasterAsync(int id);
    }
}
