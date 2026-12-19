using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.UserDtos;
using ShopProject.Domain.Entities.Users;
using System.Security.Claims;

namespace ShopProject.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthorizationService _authorizationService;

        #region [- Ctor() -]
        public UserController(IUserService userService,IAuthorizationService authorizationService)
        {
            _userService = userService;
            _authorizationService = authorizationService;
        }
        #endregion

        #region [- PostUser() -]
        [HttpPost(Name = "PostUser")]
        public async Task<IActionResult> PostUser([FromBody] PostUserDto postUserDto)
        {
            var result = await _userService.PostUser(postUserDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- PutUser() -]
        [Authorize]

        [HttpPut("{id:int}",Name = "PutUser")]
        public async Task<IActionResult> PutUser([FromRoute]int id,[FromBody] PutUserDto putUserDto)
        {
            var authorize = await _authorizationService.AuthorizeAsync(User, id, "UserOwnerOrAdmin");

            if (!authorize.Succeeded)
                return Forbid();

            var result = await _userService.PutUser(id,putUserDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- DeleteUser() -]
        [Authorize]
        [HttpDelete("{id:int}", Name = "DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromRoute] DeleteUserDto deleteUserDto)
        {
            var  user = await _authorizationService.AuthorizeAsync(User, "UserOwnerOrAdmin");

            if (!user.Succeeded)
                return Forbid();

            

            var result = await _userService.DeleteUser(deleteUserDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetAllUsers() -]
        [Authorize]
        [HttpGet(Name = "GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var user = await _authorizationService.AuthorizeAsync(User, "UserOwnerOrAdmin");

            if (!user.Succeeded)
                return Forbid(); 

            var result = await _userService.GetAllUsers();
            return result.ToActionResult();
        }
        #endregion

        #region [- GetUserById() -]
        [HttpGet("{id:int}", Name = "GetUserById")]
        public async Task<IActionResult> GetUserById([FromRoute] int id)
        {
            var result = await _userService.GetUserById(id);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetUserByEmail() -]
        [Authorize]
        [HttpGet("by-email", Name = "GetUserByEmail")]
        public async Task<IActionResult> GetUserByEmail([FromQuery] string email)
        {
            var result = await _userService.GetUserByEmail(email);
            return result.ToActionResult();
        }
        #endregion

        #region [- Login() -]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto loginUserDto)
        {
            var result = await _userService.Login(loginUserDto);

            return result.ToActionResult();
        }   







        #endregion
    }
}
