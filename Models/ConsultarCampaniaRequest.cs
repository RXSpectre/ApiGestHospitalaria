namespace ApiGestHospitalaria.Models
{
    public class ConsultarCampaniaRequest
    {
        public int IdCampania { get; set; }
        public int IdTipoProyecto { get; set; }
        public int IdEstadoCamp { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
    }
}
