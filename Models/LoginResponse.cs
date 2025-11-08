namespace ApiGestHospitalaria.Models
{
    public class LoginResponse
    {
        public string Token { get; set; } = null!;
        public int IdUsuario { get; set; }
        public string Usuario { get; set; } = null!;
        public int IdPerfil { get; set; }
        public DateTime Expiration { get; set; }
    }
}
