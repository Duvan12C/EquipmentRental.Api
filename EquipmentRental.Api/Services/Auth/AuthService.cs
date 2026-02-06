using EquipmentRental.Api.Infrastructure;
using EquipmentRental.Api.Models.Auth;
using EquipmentRental.Api.Repositories.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EquipmentRental.Api.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repo;
        private readonly JwtSettings _jwt;

        public AuthService(IAuthRepository repo, IOptions<JwtSettings> jwt)
        {
            _repo = repo;
            _jwt = jwt.Value;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            string passwordHash = HashPasswordSHA256(request.Password);

            var user = await _repo.ValidateUserAsync(request.Email, passwordHash);

            if (user == null)
                throw new Exception("Error desconocido");

            if (!string.IsNullOrEmpty(user.Mensaje))
                return new LoginResponse
                {
                    Token = null,
                    Email = request.Email
                };

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("user_id", user.UserId.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes),
                signingCredentials: creds
            );

            return new LoginResponse
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Email = user.Email!
            };
        }

        private string HashPasswordSHA256(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = sha256.ComputeHash(bytes);

            StringBuilder result = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
                result.Append(hash[i].ToString("x2"));

            return result.ToString();
        }


    }

}
