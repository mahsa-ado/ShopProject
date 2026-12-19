using ShopProject.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopProject.Application.Contracts
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
        int ExpiresInMinutes { get; }
    }
}
