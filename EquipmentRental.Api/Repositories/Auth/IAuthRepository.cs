namespace EquipmentRental.Api.Repositories.Auth
{
    public class UserAuthResult
    {
        public int? UserId { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
        public int? RolId { get; set; } 

        public string? Mensaje { get; set; }
    }


    public interface IAuthRepository
    {
        Task<UserAuthResult?> ValidateUserAsync(string email, string passwordHash);
    }
}
