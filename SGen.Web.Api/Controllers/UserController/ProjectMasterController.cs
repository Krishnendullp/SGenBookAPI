using Microsoft.AspNetCore.Mvc;
using SGen.DomainServices.Interfaces;
using SGen.Models.DTOs;

namespace SGen.Web.Api.Controllers.UserController
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectMasterController : Controller
    {
        private readonly IProjectMasterService _service;

        public ProjectMasterController(IProjectMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetAllProject")]
        public async Task<IActionResult> GetAllProject() =>
        Ok(await _service.GetAllProjectMasterAsync());

        /// <summary>
        /// নতুন Supplier Add করবে
        /// </summary>
        [HttpPost("AddProject")]
        public async Task<IActionResult> AddProjectMaster(ProjectMasterDto objModel) =>
        Ok(await _service.AddProjectMasterAsync(objModel));
    }
}
