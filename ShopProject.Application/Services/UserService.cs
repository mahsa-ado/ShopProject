using Microsoft.AspNetCore.Identity;
using ShopProject.Application.Common;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.OrderDtos;
using ShopProject.Application.Dtos.UserDtos;
using ShopProject.Application.Security;
using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Entities.Users;
using ShopProject.Domain.Enums;
using ShopProject.Domain.Repositories;
using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ICurrentUserService _currentUserService;

        #region [- Ctor() -]
        public UserService(
            IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator,
            IOrderRepository orderRepository,
            ICurrentUserService currentUserService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
            _currentUserService = currentUserService;
        }
        #endregion

        #region [- PostUser() -]
        public async Task<ServiceResult<GetUserDto>> PostUser(PostUserDto postUserDto)
        {
            if (postUserDto is null||postUserDto.Name==null||postUserDto.Password==null||postUserDto.Email==null)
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
            var email = postUserDto.Email.Trim().ToLowerInvariant();

            if (!new EmailAddressAttribute().IsValid(email))
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("Email format is invalid.");
            }

            if (postUserDto.Password.Length < 8)
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("Password must be at least 8 characters long.");
            }
           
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
                Role = Role.Customer
            };

            user.Password = _passwordHasher.HashPassword(user, postUserDto.Password);

            await _userRepository.Insert(user);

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
        public async Task<ServiceResult<GetUserDto>> PutUser(int id,PutUserDto putUserDto)
        {
            if (id<=0||putUserDto is null||putUserDto.Name is null||putUserDto.Email is null)
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("User data was not provided.");
            }
           
            var user = await _userRepository.SelectUserById(id);
            if (user is null)
            {
                return ServiceResult<GetUserDto>
                    .NotFound("User was not found.");
            }
            if (_currentUserService.UserId!=user.Id)
            {
                return ServiceResult<GetUserDto>
                    .Forbidden("only the owner can edit this");
            }

            user.Name = putUserDto.Name.Trim();
            user.Email = putUserDto.Email.Trim(); ;

            var userWithEmail = await _userRepository.SelectUserByEmail(user.Email);
            if (userWithEmail is not null && userWithEmail.Id != user.Id)
            {
                return ServiceResult<GetUserDto>
                    .BadRequest("A user with this email already exists.");
            }
            await _userRepository.Update(user);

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

            if (!_currentUserService.CanAccess(deleteUserDto.Id))
            {
                return ServiceResult<GetUserDto>.Forbidden("You are not allowed to access this user.");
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
           

            await _userRepository.Delete(user);

            return ServiceResult<GetUserDto>.Success(userDto);
        }
        #endregion

        #region [- GetAllUsers() -]
        public async Task<ServiceResult<List<GetUserDto>>> GetAllUsers()
        {
            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<List<GetUserDto>>.Forbidden("admin access is required.");
            }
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

        #region [- GetByIdUser() -]
        public async Task<ServiceResult<GetUserDto?>> GetByIdUser(int id)
        {
            if (!_currentUserService.CanAccess(id))
            {
                return ServiceResult<GetUserDto?>.Forbidden("You are not allowed to access this user.");
            }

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

        #region [- GetByEmailUser() -]
        public async Task<ServiceResult<GetUserDto?>> GetByEmailUser(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return ServiceResult<GetUserDto?>
                    .BadRequest("Email is required.");
            }

            var user = await _userRepository.SelectUserByEmail(email.Trim());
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

        #region [- LoginUser() -]
        public async Task<ServiceResult<LoginResponseUserDto>> LoginUser(LoginUserDto loginUserDto)

        {
            if (loginUserDto is null)
            {
                return ServiceResult<LoginResponseUserDto>
                    .BadRequest("Login data was not provided.");
            }
            if (string.IsNullOrWhiteSpace(loginUserDto.Email) || string.IsNullOrWhiteSpace(loginUserDto.Password))

            {
                return ServiceResult<LoginResponseUserDto>.BadRequest("Invalid email or password.");

            }

            var user = await _userRepository.SelectUserByEmail(loginUserDto.Email.Trim());
            if (user is null)

            {
                return ServiceResult<LoginResponseUserDto>.Unauthorized("Invalid email or password.");

            }
            var passwordResult = _passwordHasher.VerifyHashedPassword(user, user.Password, loginUserDto.Password);
            if (passwordResult == PasswordVerificationResult.Failed)
            {
                return ServiceResult<LoginResponseUserDto>
                .Unauthorized("Invalid email or password.");
            }
            var token = _jwtTokenGenerator.GenerateToken(user);
            var loginDto = new LoginResponseUserDto()
            {
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresInMinutes = _jwtTokenGenerator.ExpiresInMinutes,
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,

            };
            return ServiceResult<LoginResponseUserDto>.Success(loginDto);


        }

        #endregion  

        }
    }
