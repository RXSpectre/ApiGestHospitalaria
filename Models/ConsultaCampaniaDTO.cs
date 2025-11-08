namespace ApiGestHospitalaria.Models
{
    public class ConsultaCampaniaDTO
    {
        public IEnumerable<CampaniaListaDTO> Campanias { get; set; }
        public IEnumerable<CantidadesCampDTO> Cantidades { get; set; }

       
    }
}
