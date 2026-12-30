using ShopProject.Domain.Entities.Users;

namespace ShopProject.Domain.Repositories
{
    public interface IUserRepository
    {
        #region [- Insert() -]
        Task Insert(User user);
        #endregion

        #region [- Update() -]
        Task Update(User user);
        #endregion

        #region [- Delete() -]
        Task Delete(User user);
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
