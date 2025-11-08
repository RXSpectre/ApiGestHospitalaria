using ApiGestHospitalaria.Models;
using ApiGestHospitalaria.Repositories;

namespace ApiGestHospitalaria.Services
{
    public class AuthService
    {

        private readonly UsuarioRepository _repo;
        private readonly JwtService _jwt;

        public AuthService(UsuarioRepository repo, JwtService jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<LoginResponse?> LoginAsync(string usuario, string password)
        {
            var user = await _repo.GetByUsernameAsync(usuario);
            if (user == null) return null;

            string passwordHash = user.password as string ?? string.Empty;
            bool ok = BCrypt.Net.BCrypt.Verify(password, passwordHash);
            if (!ok) return null;

            int idUsuario = (int)user.id_usuario;
            int idPerfil = Convert.ToInt32(user.id_perfil);
            var (token, expiration) = _jwt.GenerateToken(idUsuario, usuario, idPerfil);

            // Actualizar ultimo_login (no bloquear la respuesta)
            _ = _repo.UpdateUltimoLoginAsync(idUsuario, DateTime.UtcNow);

            return new LoginResponse
            {
                Token = token,
                IdUsuario = idUsuario,
                Usuario = usuario,
                IdPerfil = idPerfil,
                Expiration = expiration
            };
        }



    }
}
