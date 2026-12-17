using System;
using System.Collections.Generic;
using System.Text;

namespace ShopProject.Application.Dtos.UserDtos
{
    public class LoginResponseUserDto
    {
        namespace ShopProject.Application.Dtos.UserDtos
    {
        public class LoginResponseDto
        {
            public string AccessToken { get; set; } = string.Empty;
            public string TokenType { get; set; } = "Bearer";
            public int ExpiresInMinutes { get; set; }

            public int UserId { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
        }
    }

}
}
