
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.UserDtos;
using ShopProject.Domain.Entities.Users;
using ShopProject.Api.Extensions;

namespace ShopProject.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        #region [- Ctor() -]
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        #endregion

        #region [- PostUser() -]
        [AllowAnonymous]
        [HttpPost(Name ="PostUser")]
        public async Task<IActionResult> PostUser([FromBody] PostUserDto postUserDto)
        {
            var result = await _userService.PostUser(postUserDto);
            return result.ToActionResult();
        }

        #endregion
 
        #region [- PutUser() -]
        [Authorize]
        [HttpPut("{id:int}", Name = "PutUser")]
        public async Task<IActionResult> PutUser([FromRoute] int id, [FromBody] PutUserDto putUserDto)
        {

            var result = await _userService.PutUser(id, putUserDto);

            return result.ToActionResult();
        }

        #endregion

        #region [- DeleteUser() -]
        [HttpDelete("{id:int}",Name = "DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromRoute]DeleteUserDto deleteUserDto)
        {

            var result = await _userService.DeleteUser(deleteUserDto);

            return result.ToActionResult();
        }
        #endregion

        #region [- GetAllUser() -]
        [Authorize(Roles =Role.Admin)]
        [HttpGet(Name = "GetAllUser")]
        public async Task<IActionResult> GetAllUser()
        {
            var result = await _userService.GetAllUsers();

            return result.ToActionResult();
        }
        #endregion

        #region [- GetUserById() -]
        [HttpGet("{id:int}", Name = "GetUserById")]
        public async Task<IActionResult> GetUserById([FromRoute]int id)
        { 

            var result = await _userService.GetByIdUser(id);

            return result.ToActionResult();
        }
        #endregion

        #region [- GetUserByEmail() -]
        [Authorize(Roles = Role.Admin)]
        [HttpGet("by-email", Name = "GetUserByEmail")]
        public async Task<IActionResult> GetUserByEmail(
            [FromQuery] string email)
        {
            var result = await _userService.GetByEmailUser(email);

            return result.ToActionResult();
        }
        #endregion

        #region [- Login() -]
        [AllowAnonymous]
        [HttpPost("login",Name = "Login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto loginUserDto)
        {
            var result = await _userService.LoginUser(loginUserDto);

            return result.ToActionResult();
        } 
        #endregion

    }
}
