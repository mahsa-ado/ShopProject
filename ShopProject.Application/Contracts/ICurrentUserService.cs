namespace ShopProject.Application.Security
{
    public interface ICurrentUserService
    {
        int? UserId { get; }

        bool IsAdmin { get; }

        bool IsAuthenticated { get; }

        bool CanAccess(int ownerUserId);
    }
}