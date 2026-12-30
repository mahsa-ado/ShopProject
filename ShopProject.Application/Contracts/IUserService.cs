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

        #region [- GetByIdUser() -]
        Task<ServiceResult<GetUserDto?>> GetByIdUser(int id);
        #endregion

        #region [- GetByEmailUser() -]
        Task<ServiceResult<GetUserDto?>> GetByEmailUser(string email);
        #endregion

        #region [- LoginUser() -]
        Task<ServiceResult<LoginResponseUserDto>> LoginUser(LoginUserDto loginUserDto );

        #endregion    
    }
}