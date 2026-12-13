using Microsoft.AspNetCore.Mvc;
using ShopProject.ApplicationServices.Contracts;
using ShopProject.ApplicationServices.Dtos.Users;

namespace ShopProject.Presentation.Controllers
{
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
        [HttpPost(Name = "PostUser")]
        public async Task<IActionResult> PostUser([FromBody] PostUserDto postUserDto)
        {
            var result = await _userService.PostUser(postUserDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- PutUser() -]
        [HttpPut(Name = "PutUser")]
        public async Task<IActionResult> PutUser([FromBody] PutUserDto putUserDto)
        {
            var result = await _userService.PutUser(putUserDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- DeleteUser() -]
        [HttpDelete("{id:int}", Name = "DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromRoute] int id)
        {
            var deleteUserDto = new DeleteUserDto
            {
                Id = id
            };

            var result = await _userService.DeleteUser(deleteUserDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetAllUsers() -]
        [HttpGet(Name = "GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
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
    }
}
