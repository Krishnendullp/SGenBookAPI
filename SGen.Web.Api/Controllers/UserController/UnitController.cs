using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGen.DomainServices.Interfaces;

namespace SGen.Web.Api.Controllers.UserController
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitController : ControllerBase
    {
        private readonly IUnitService _service;

        public UnitController(IUnitService service)
        {
            _service = service;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllUnit() =>
        Ok(await _service.GetAllUnitAsync());
    }
}
