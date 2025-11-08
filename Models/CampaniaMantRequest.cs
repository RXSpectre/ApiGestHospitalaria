namespace ApiGestHospitalaria.Models
{
    public class CampaniaMantRequest
    {
        public CampaniaDTO campaniaDTO { get; set; }

        public List<CampaniaCentroDto> campaniaCentroDtos { get; set; }

        public List<CampaniaPersonalDto> campaniaPersonalDtos { get; set; }

        public List<CampaniaProductoDto> campaniaProductoDtos { get; set; }

        public List<CampaniaObjetivoDto> campaniaObjetivoDtos { get; set; }

        public string flagMant { get; set; }

        public CampaniaMantRequest()
        {
            campaniaDTO = new CampaniaDTO();

            campaniaCentroDtos = new List<CampaniaCentroDto>();
            campaniaPersonalDtos = new List<CampaniaPersonalDto>();
            campaniaProductoDtos = new List<CampaniaProductoDto>();
            campaniaObjetivoDtos = new List<CampaniaObjetivoDto>();
        }
    }
}
