using ShopProject.ApplicationServices.Common;
using ShopProject.ApplicationServices.Dtos.Users;

namespace ShopProject.ApplicationServices.Contracts
{
    public interface IUserService
    {
        #region [- PostUser() -]
        Task<ServiceResult<GetUserDto>> PostUser(PostUserDto postUserDto);
        #endregion

        #region [- PutUser() -]
        Task<ServiceResult<GetUserDto>> PutUser(PutUserDto putUserDto);
        #endregion

        #region [- DeleteUser() -]
        Task<ServiceResult<GetUserDto>> DeleteUser(DeleteUserDto deleteUserDto);
        #endregion

        #region [- GetAllUsers() -]
        Task<ServiceResult<List<GetUserDto>>> GetAllUsers();
        #endregion

        #region [- GetUserById() -]
        Task<ServiceResult<GetUserDto?>> GetUserById(int id);

        #region [- GetUserByEmail() -]
        Task<ServiceResult<GetUserDto?>> GetUserByEmail(string email);
        #endregion
        #endregion
    }
}
