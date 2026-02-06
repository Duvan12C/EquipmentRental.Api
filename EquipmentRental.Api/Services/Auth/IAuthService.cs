using EquipmentRental.Api.Models.Auth;

namespace EquipmentRental.Api.Services.Auth
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
    }
}
