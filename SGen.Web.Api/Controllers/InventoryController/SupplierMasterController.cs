using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGen.DomainServices.Interfaces;
using SGen.Models.DTOs;

namespace SGen.Web.Api.Controllers.InventoryController
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierMasterController : ControllerBase
    {
        private readonly ISupplierMasterService _service;

        public SupplierMasterController(ISupplierMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetAllSupplier")]
        public async Task<IActionResult> GetAllSupplierMaster() =>
        Ok(await _service.GetAllSupplierMasterAsync());

        
        /// <summary>
        /// নতুন Supplier Add করবে
        /// </summary>
        [HttpPost("AddSupplier")]
        public async Task<IActionResult> AddSupplierMaster(SupplierMasterDto objModel) =>
        Ok(await _service.AddSupplierMasterAsync(objModel));
    }
}
