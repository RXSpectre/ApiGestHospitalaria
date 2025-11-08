using ApiGestHospitalaria.Models;
using Dapper;
using MySqlConnector;

namespace ApiGestHospitalaria.Repositories
{
    public class ParametroRepository
    {
        private readonly string _connectionString;

        public ParametroRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        private MySqlConnection GetConnection() => new MySqlConnection(_connectionString);

        public async Task<IEnumerable<ParametroDTO>> ConsultarParametrosAsync(string codPrm, string descrip_in)
        {
            using var conn = GetConnection();
            string storedProcedure = "usp_consultar_parametros";

            // Dapper soporta procedimientos almacenados con CommandType.StoredProcedure
            var result = await conn.QueryAsync<ParametroDTO>(
                storedProcedure,
                new { CodPrm = codPrm , Descrip_in = descrip_in },
                commandType: System.Data.CommandType.StoredProcedure
            );

            return result;
        }

    }
}
