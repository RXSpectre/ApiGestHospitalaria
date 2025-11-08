using ApiGestHospitalaria.Models;
using ApiGestHospitalaria.Repositories;

namespace ApiGestHospitalaria.Services
{
    public class CampaniaService
    {

        private readonly CampaniaRepository _repo;

        public CampaniaService(CampaniaRepository repo)
        {
            _repo = repo;
        }


        public async Task<ConsultaCampaniaDTO> ConsultarCampaniasAsync(ConsultarCampaniaRequest request)
        {
            return await _repo.ConsultarCampaniasAsync(
                request.IdCampania,
                request.IdTipoProyecto,
                request.IdEstadoCamp,
                request.FechaInicio,
                request.FechaFin
            );
        }


        public async Task<IEnumerable<CampaniaPersonalDto>> ConsultarPersonalAsync(int idCampania)
        {
            return await _repo.ConsultarCampaniaPersonalAsync(idCampania);
        }

        public async Task<IEnumerable<CampaniaProductoDto>> ConsultarProductosAsync(int idCampania)
        {
            return await _repo.ConsultarCampaniaProductosAsync(idCampania);
        }

        public async Task<IEnumerable<CampaniaObjetivoDto>> ConsultarObjetivosAsync(int idCampania)
        {
            return await _repo.ConsultarCampaniaObjetivosAsync(idCampania);
        }

        public async Task<IEnumerable<CampaniaCentroDto>> ConsultarCentrosAsync(int idCampania)
        {
            return await _repo.ConsultarCampaniaCentrosAsync(idCampania);
        }


        public async Task<ResponseOperacion> InsertarCampaniaAsync(CampaniaMantRequest request)
        {
            try
            {

                int nuevoId = 0;

                //Obtendra el idCampania cuando se quiera hacer un edición
                nuevoId = request.campaniaDTO.IdCampania;

                var result = await _repo.MantenerCampaniaAsync(request.campaniaDTO, request.flagMant);

                if (result.CodRespuesta != 1)
                    throw new Exception(request.flagMant == "I" ?"Error insertando campaña" : "Error actualizando campaña");

                nuevoId = result.NuevoId;
                
                // 2️ Insertar Centros asignados
                foreach (var item in request.campaniaCentroDtos)
                {
                    var resp = await _repo.InsertarCampaniaCentro(nuevoId, item.id_centro_medico);
                    if (resp.CodRespuesta != 1)
                        throw new Exception("Error insertando centros");
                }

                // 3️ Insertar Personal asignado
                foreach (var item in request.campaniaPersonalDtos)
                {
                    var resp = await _repo.InsertarCampaniaPersonal(nuevoId, item.id_personal_visita);
                    if (resp.CodRespuesta != 1)
                        throw new Exception("Error insertando personal");
                }

                // 4️ Insertar Productos vinculados
                foreach (var item in request.campaniaProductoDtos)
                {
                    var resp = await _repo.InsertarCampaniaProducto(nuevoId, item.id_producto);
                    if (resp.CodRespuesta != 1)
                        throw new Exception("Error insertando productos");
                }

                // 5️ Insertar Objetivos de la campaña
                foreach (var item in request.campaniaObjetivoDtos)
                {
                    var resp = await _repo.InsertarCampaniaObjetivo(
                        nuevoId,
                        item.descripcion,
                        item.id_tipo_objetivo,
                        item.meta,
                        item.unidad
                    );

                    if (resp.CodRespuesta != 1)
                        throw new Exception("Error insertando objetivos");
                }

                // Todo OK 
                return new ResponseOperacion
                {
                    CodRespuesta = 1,
                    NuevoId = nuevoId
                };
            }
            catch (Exception ex)
            {
                return new ResponseOperacion
                {
                    CodRespuesta = 0,
                    NuevoId = 0
                };
            }
        }

        public async Task<ResponseOperacion> EliminarCampaniaAsync(CampaniaMantRequest request) {

            var response = new ResponseOperacion();
            try
            {
                int idCampania = request.campaniaDTO.IdCampania;


                //Eliminación centros
                response = await _repo.EliminarCampaniaCentros(idCampania);

                if (response.CodRespuesta != 1)
                    throw new Exception("Error eliminando centros");

                //Eliminación personal o ejecutores asignados
                response = await _repo.EliminarCampaniaPersonal(idCampania);
                if (response.CodRespuesta != 1)
                    throw new Exception("Error eliminando ejecutores asignados");

                //Eliminación de productos
                response = await _repo.EliminarCampaniaProductos(idCampania);
                if (response.CodRespuesta != 1)
                    throw new Exception("Error eliminando productos");

                //Eliminación de objetivos
                response = await _repo.EliminarCampaniaObjetivos(idCampania);
                if (response.CodRespuesta != 1)
                    throw new Exception("Error eliminando productos");

                //Eliminación total , incluyendo la campaña
                if (request.flagMant.Equals("D")) {
                    var result = await _repo.MantenerCampaniaAsync(request.campaniaDTO,request.flagMant);
                }

            }
            catch (Exception)
            {
                response.CodRespuesta = 0;
                response.NuevoId = 0;
            }
            return response;
        }


        public async Task<ResponseOperacion> EditarCampaniaAsync(CampaniaMantRequest request) {
            
            var response = new ResponseOperacion();

            try
            {
               //Primero eliminamos todos las tablas hijas de campania
               response =  await EliminarCampaniaAsync(request);

               if (response.CodRespuesta != 1)
                    throw new Exception("Ocurrio un problema en la eliminación");

                //Luego insertamos nuevas tablas hijas
                response = await InsertarCampaniaAsync(request);

                if (response.CodRespuesta != 1)
                    throw new Exception("Ocurrio un problema en la inserción");

            }
            catch (Exception)
            {
                response.CodRespuesta = 0;
                response.NuevoId = 0;
            }

            return response;
        }

    }
}
