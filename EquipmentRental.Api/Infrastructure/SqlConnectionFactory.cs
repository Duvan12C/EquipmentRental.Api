using Microsoft.Data.SqlClient;

namespace EquipmentRental.Api.Infrastructure
{
    public class SqlConnectionFactory(IConfiguration configuration)
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection");

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}