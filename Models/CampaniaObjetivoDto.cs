namespace ApiGestHospitalaria.Models
{
    public class CampaniaObjetivoDto
    {
        public int id_campania { get; set; }
        public string descripcion { get; set; }
        public int id_tipo_objetivo { get; set; }
    //    public string DscTipoObjetivo { get; set; }
        public decimal meta { get; set; }
        public string unidad { get; set; }
    }
}
