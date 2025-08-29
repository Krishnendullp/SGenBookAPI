using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGen.DomainServices.Interfaces;
using SGen.Models.DTOs;

namespace SGen.Web.Api.Controllers.UserController
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrderController : ControllerBase
    {
        private readonly IPurchaseOrderService _service;

        public PurchaseOrderController(IPurchaseOrderService service)
        {
            _service = service;
        }

        [HttpGet("GetAllPurchase")]
        public async Task<IActionResult> GetAllPurchase() =>
        Ok(await _service.GetAllPurchaseOrderAsync());

        [HttpGet("GetByIdPurchase")]
        public async Task<IActionResult> GetByIdPurchase(int id) =>
        Ok(await _service.GetPurchaseOrderByIdAsAsync(id));

        [HttpPost("AddPurchase")]
        public async Task<IActionResult> AddPurchase(PurchaseOrderDto objModel) =>
        Ok(await _service.AddPurchaseOrderAsync(objModel));

        [HttpPut("UpdatePurchase")]
        public async Task<IActionResult> UpdatePurchase(PurchaseOrderDto objModel) =>
        Ok(await _service.UpdatePurchaseOrderAsync(objModel));
    }
}
