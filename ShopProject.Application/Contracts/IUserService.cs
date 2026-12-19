using ShopProject.Application.Common;
using ShopProject.Application.Dtos.UserDtos;

namespace ShopProject.Application.Contracts
{
    public interface IUserService
    {
        #region [- PostUser() -]
        Task<ServiceResult<GetUserDto>> PostUser(PostUserDto postUserDto);
        #endregion

        #region [- PutUser() -]
        Task<ServiceResult<GetUserDto>> PutUser(int id, PutUserDto putUserDto);
        #endregion

        #region [- DeleteUser() -]
        Task<ServiceResult<GetUserDto>> DeleteUser(DeleteUserDto deleteUserDto);
        #endregion

        #region [- GetAllUsers() -]
        Task<ServiceResult<List<GetUserDto>>> GetAllUsers();
        #endregion

        #region [- GetUserById() -]
        Task<ServiceResult<GetUserDto?>> GetUserById(int id);
        #endregion

        #region [- GetUserByEmail() -]
        Task<ServiceResult<GetUserDto?>> GetUserByEmail(string email);
        #endregion

        #region [- Login() -]
        Task<ServiceResult<LoginResponseUserDto>> Login(LoginUserDto loginUserDto );

        #endregion    
    }
}