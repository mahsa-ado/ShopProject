using ShopProject.Application.Contracts;
using ShopProject.Application.Security;
using ShopProject.Domain.Entities.Users;
using System.Security.Claims;

namespace ShopProject.Api.Security
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly ClaimsPrincipal? _user;

        public CurrentUserService(IHttpContextAccessor accessor)
        {
            if (accessor.HttpContext != null)
            {
                _user = accessor.HttpContext.User;
            }
            else
            {
                _user = null;
            }
        }

        public bool IsAuthenticated
        {
            get
            {
                if (_user?.Identity?.IsAuthenticated == true)
                {
                    return true;
                }

                return false;
            }
        }

        public int? UserId
        {
            get
            {
                var userIdValue = _user?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(userIdValue, out var id))
                {
                    return id;
                }

                return null;
            }

        }
        public bool IsAdmin
        {
            get
            {
                if (_user?.IsInRole(Role.Admin) == true)
                {
                    return true;
                }

                return false;
            }
        }

        public bool CanAccess(int ownerUserId)
        {
            if (IsAdmin)
            {
                return true;
            }

            if (UserId == ownerUserId)
            {
                return true;
            }

            return false;
        }
    }
}

