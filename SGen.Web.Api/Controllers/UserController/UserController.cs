using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGen.DomainServices.Interfaces;
using SGen.Models.DTOs;

namespace SGen.Web.Api.Controllers.UserController
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{id}")]
        public ActionResult<UserDto> GetUserById(int id)
        {
            var user = _userService.GetUserName(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }
    }
}
