using ShopProject.Domain.DomainModels.Users;

namespace ShopProject.Domain.Services.Contracts
{
    public interface IUserRepository
    {
        #region [- InsertUser() -]
        Task InsertUser(User user);
        #endregion

        #region [- UpdateUser() -]
        Task UpdateUser(User user);
        #endregion

        #region [- DeleteUser() -]
        Task DeleteUser(User user);
        #endregion

        #region [- SelectUserById() -]
        Task<User?> SelectUserById(int id);
        #endregion

        #region [- SelectAllUsers() -]
        Task<List<User>> SelectAllUsers();
        #endregion

        #region [- SelectUserByEmail() -]
        Task<User?> SelectUserByEmail(string email);
        #endregion
    }
}
