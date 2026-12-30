using Microsoft.EntityFrameworkCore;
using ShopProject.Domain.Entities.Users;
using ShopProject.Domain.Repositories;
using ShopProject.Infrastructure.Persistence;

namespace ShopProject.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ProjectDbContext _projectDbContext;

        #region [- Ctor() -]
        public UserRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        }
        #endregion

        #region [- Insert() -]
        public async Task Insert(User user)
        {
            try
            {
                  _projectDbContext.Users.Add(user);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task Update(User user)
        {
            try
            {
                _projectDbContext.Users.Update(user);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(User user)
        {
            try
            {
                _projectDbContext.Users.Remove(user);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectUserById() -]
        public async Task<User?> SelectUserById(int id)
        {
            try
            {
                return await _projectDbContext.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(user => user.Id == id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectAllUsers() -]
        public async Task<List<User>> SelectAllUsers()
        {
            try
            {
                return await _projectDbContext.Users
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectUserByEmail() -]
        public async Task<User?> SelectUserByEmail(string email)
        {
            try
            {
                return await _projectDbContext.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(user => user.Email == email);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
