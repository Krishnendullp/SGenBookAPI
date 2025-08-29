using Microsoft.AspNetCore.Mvc;
using SGen.DomainServices.Interfaces;
using SGen.DomainServices.Services;
using SGen.Models.DTOs;

namespace SGen.Web.Api.Controllers.UserController
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemMasterController : ControllerBase
    {
        private readonly IItemMasterService _service;

        public ItemMasterController(IItemMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetAllItem")]
        public async Task<IActionResult> GetAllItem() =>
        Ok(await _service.GetAllItemMasterAsync());

        /// <summary>
        /// নতুন ItemMaster Add করবে
        /// </summary>
        [HttpPost("AddItemMaster")]
        public async Task<IActionResult> AddItemMaster(ItemMasterDto objModel) =>
        Ok(await _service.AddItemMasterAsync(objModel));

        /// <summary>
        /// নতুন ItemMaster Update করবে
        /// </summary>
        [HttpPut("UpdateItemMaster")]
        public async Task<IActionResult> UpdateItemMaster(ItemMasterDto objModel) =>
        Ok(await _service.UpdateItemMasterAsync(objModel));
    }
}
