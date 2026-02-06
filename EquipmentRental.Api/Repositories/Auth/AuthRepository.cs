using EquipmentRental.Api.Infrastructure;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EquipmentRental.Api.Repositories.Auth
{
    public class AuthRepository : IAuthRepository
    {
        private readonly SqlConnectionFactory _factory;

        public AuthRepository(SqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<UserAuthResult?> ValidateUserAsync(string email, string passwordHash)
        {
            using var conn = _factory.CreateConnection();
            using var cmd = new SqlCommand("dbo.sp_authUser", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            // 👉 CASO 1: el SP devolvió SOLO Mensaje (error)
            if (reader.FieldCount == 1 && reader.GetName(0) == "Mensaje")
            {
                return new UserAuthResult
                {
                    Mensaje = reader.GetString(0)
                };
            }

            // 👉 CASO 2: login exitoso (devuelve datos del usuario)
            return new UserAuthResult
            {
                UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                RolId = reader.GetInt32(reader.GetOrdinal("rol_id"))
            };
        }



    }
}
