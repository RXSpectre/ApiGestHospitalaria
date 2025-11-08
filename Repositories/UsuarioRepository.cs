using Dapper;
using MySqlConnector;

namespace ApiGestHospitalaria.Repositories
{
    public class UsuarioRepository
    {
        private readonly string _connectionString;
        public UsuarioRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        private MySqlConnection GetConnection() => new MySqlConnection(_connectionString);

        public async Task<dynamic?> GetByUsernameAsync(string username)
        {
            using var conn = GetConnection();
            string sql = "SELECT id_usuario, nombres, apellidos, usuario, password, email, id_perfil, estado, ultimo_login, fecha FROM tb_usuario WHERE usuario = @username LIMIT 1";
            return await conn.QueryFirstOrDefaultAsync(sql, new { username });
        }

        public async Task UpdateUltimoLoginAsync(int idUsuario, DateTime fecha)
        {
            using var conn = GetConnection();
            string sql = "UPDATE tb_usuario SET ultimo_login = @fecha WHERE id_usuario = @id";
            await conn.ExecuteAsync(sql, new { fecha, id = idUsuario });
        }

    }
}
