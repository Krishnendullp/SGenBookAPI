using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGen.DomainServices.Interfaces;
using SGen.Models.DTOs;

namespace SGen.Web.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        public AuthController(ITokenService tokenService) => _tokenService = tokenService;

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserDto dto)
        {
            // demo static check (for testing) — production: validate DB password/hash
            if (dto.UsaerName == "demo" && dto.Password == "demo123")
            {
                var user = new UserDto { Id = dto.Id, UsaerName = "demo" };
                var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111"); // demo tenant
                var companyId = Guid.Parse("22222222-2222-2222-2222-222222222222"); // demo company

                var token = _tokenService.GenerateToken(user, tenantId, companyId);
                return Ok(new { token });
            }
            return Unauthorized();
        }
    }
}
