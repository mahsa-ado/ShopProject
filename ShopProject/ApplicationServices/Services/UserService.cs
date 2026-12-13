using Microsoft.AspNetCore.Identity;
using ShopProject.ApplicationServices.Common;
using ShopProject.ApplicationServices.Contracts;
using ShopProject.ApplicationServices.Dtos.Users;
using ShopProject.Domain.DomainModels.Users;
using ShopProject.Domain.Services.Contracts;

namespace ShopProject.ApplicationServices.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;

        #region [- Ctor() -]
        public UserService(
            IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }
        #endregion

        #region [- PostUser() -]
        public async Task<ServiceResult<GetUserDto>> PostUser(PostUserDto postUserDto)
        {
            if (postUserDto is null)
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("User data was not provided.");
            }

            if (string.IsNullOrWhiteSpace(postUserDto.Name) ||
                string.IsNullOrWhiteSpace(postUserDto.Email) ||
                string.IsNullOrWhiteSpace(postUserDto.Password))
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("Name, email, and password are required.");
            }

            var name = postUserDto.Name.Trim();
            var email = postUserDto.Email.Trim();

            var existingUser = await _userRepository.SelectUserByEmail(email);
            if (existingUser is not null)
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("A user with this email already exists.");
            }

            var user = new User
            {
                Name = name,
                Email = email,
                Password = string.Empty
            };

            user.Password = _passwordHasher.HashPassword(user, postUserDto.Password);

            await _userRepository.InsertUser(user);

            var userDto = new GetUserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };

            return ServiceResult<GetUserDto>.Created(userDto);
        }
        #endregion

        #region [- PutUser() -]
        public async Task<ServiceResult<GetUserDto>> PutUser(PutUserDto putUserDto)
        {
            if (putUserDto is null)
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("User data was not provided.");
            }

            if (putUserDto.Id <= 0 ||
                string.IsNullOrWhiteSpace(putUserDto.Name) ||
                string.IsNullOrWhiteSpace(putUserDto.Email))
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("User data is invalid.");
            }

            var user = await _userRepository.SelectUserById(putUserDto.Id);
            if (user is null)
            {
                return ServiceResult<GetUserDto>
                    .NotFound("User was not found.");
            }

            var email = putUserDto.Email.Trim();
            var userWithEmail = await _userRepository.SelectUserByEmail(email);
            if (userWithEmail is not null && userWithEmail.Id != user.Id)
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("A user with this email already exists.");
            }

            user.Name = putUserDto.Name.Trim();
            user.Email = email;

            await _userRepository.UpdateUser(user);

            var userDto = new GetUserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };

            return ServiceResult<GetUserDto>.Success(userDto);
        }
        #endregion

        #region [- DeleteUser() -]
        public async Task<ServiceResult<GetUserDto>> DeleteUser(DeleteUserDto deleteUserDto)
        {
            if (deleteUserDto is null || deleteUserDto.Id <= 0)
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("The user ID is invalid.");
            }

            var user = await _userRepository.SelectUserById(deleteUserDto.Id);
            if (user is null)
            {
                return ServiceResult<GetUserDto>
                    .NotFound("User was not found.");
            }

            var userDto = new GetUserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };

            await _userRepository.DeleteUser(user);

            return ServiceResult<GetUserDto>.Success(userDto);
        }
        #endregion

        #region [- GetAllUsers() -]
        public async Task<ServiceResult<List<GetUserDto>>> GetAllUsers()
        {
            var users = await _userRepository.SelectAllUsers();
            var userDtos = new List<GetUserDto>();

            foreach (var user in users)
            {
                userDtos.Add(new GetUserDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email
                });
            }

            return ServiceResult<List<GetUserDto>>.Success(userDtos);
        }
        #endregion

        #region [- GetUserById() -]
        public async Task<ServiceResult<GetUserDto?>> GetUserById(int id)
        {
            if (id <= 0)
            {
                return ServiceResult<GetUserDto?>
                    .BadRequest("The user ID is invalid.");
            }

            var user = await _userRepository.SelectUserById(id);
            if (user is null)
            {
                return ServiceResult<GetUserDto?>
                    .NotFound("User was not found.");
            }

            var userDto = new GetUserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };

            return ServiceResult<GetUserDto?>.Success(userDto);
        }
        #endregion
    }
}
