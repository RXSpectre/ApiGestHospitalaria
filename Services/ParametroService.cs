using ApiGestHospitalaria.Models;
using ApiGestHospitalaria.Repositories;

namespace ApiGestHospitalaria.Services
{
    public class ParametroService
    {
        private readonly ParametroRepository _repo;

        public ParametroService(ParametroRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ParametroDTO>> ObtenerParametrosAsync(string codPrm,string descrip_in)
        {
            return await _repo.ConsultarParametrosAsync(codPrm, descrip_in);
        }
    }
}
