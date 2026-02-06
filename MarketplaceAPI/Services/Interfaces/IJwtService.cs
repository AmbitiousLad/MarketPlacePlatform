using MarketplaceAPI.Models;

namespace MarketplaceAPI.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}