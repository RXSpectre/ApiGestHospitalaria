namespace ApiGestHospitalaria.Models
{
    public class CampaniaListaDTO
    {
        public int IdCampania { get; set; }
        public string Nombre { get; set; }
        public int IdTipoProyecto { get; set; }
        public string DscTipoProyecto { get; set; }
        public string Descripcion { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
        public int IdAlcanceCamp { get; set; }
        public int IdEstadoCamp { get; set; }
        public string dscEstado { get; set; }
    }
}
