using ApiGestHospitalaria.Models;
using Dapper;
using MySqlConnector;
using System.Data;
using System.Globalization;

namespace ApiGestHospitalaria.Repositories
{
    public class CampaniaRepository
    {
        private readonly string _connectionString;

        public CampaniaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        private MySqlConnection CreateConnection() => new MySqlConnection(_connectionString);


        //  Mantenimiento principal
        public async Task<ResponseOperacion> MantenerCampaniaAsync(CampaniaDTO campania, string flagMant)
        {
            //Cambiar a formato yyyy/MM/dd -> este si es aceptado por mysql y no necesita ser convertido a datetime
            string[] fechaInicioA = campania.FechaInicio.Split('/');
            if (fechaInicioA[0].Length == 1)
                fechaInicioA[0] = "0" + fechaInicioA[0];
            if (fechaInicioA[1].Length == 1)
                fechaInicioA[1] = "0" + fechaInicioA[1];


            string[] fechaFinalA = campania.FechaFin.Split('/');
            if (fechaFinalA[0].Length == 1)
                fechaFinalA[0] = "0" + fechaFinalA[0];
            if (fechaFinalA[1].Length == 1)
                fechaFinalA[1] = "0" + fechaFinalA[1];

            campania.FechaInicio = string.Join("/", fechaInicioA);
            campania.FechaFin = string.Join("/", fechaFinalA);

            // Convertimos del formato "dd/MM/yyyy" a un DateTime
            DateTime fechaInicio = DateTime.ParseExact(
                campania.FechaInicio,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture
            );


            // Convertimos del formato "dd/MM/yyyy" a un DateTime
            DateTime fechaFin = DateTime.ParseExact(
                campania.FechaFin,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture
            );

            using var connection = CreateConnection();
            var response = await connection.QueryFirstOrDefaultAsync<ResponseOperacion>(
                "usp_mant_datosgenerales_camp",
                new
                {
                    id_campania_in = campania.IdCampania,
                    nombre_in = campania.Nombre,
                    id_tipo_proyecto_in = campania.IdTipoProyecto,
                    descripcion_in = campania.Descripcion,
                    fecha_inicio_in = fechaInicio,
                    fecha_fin_in = fechaFin,
                    id_alcance_camp_in = campania.IdAlcanceCamp,
                    flagMant_in = flagMant
                },
                commandType: CommandType.StoredProcedure
            );

            return response ?? new ResponseOperacion { CodRespuesta = 0, NuevoId = 0 };
        }

        //  Insertar centro médico asignado a campaña
        public async Task<ResponseOperacion> InsertarCampaniaCentro(int idCampania, int idCentro)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<ResponseOperacion>(
                 "usp_insertar_campania_centros",
                 new { id_campania_in = idCampania, id_centro_medico_in = idCentro },
                 commandType: CommandType.StoredProcedure
             );

            return result ?? new ResponseOperacion { CodRespuesta = 0, NuevoId = 0 };
        }

        // Eliminar centros asignados a campaña
        public async Task<ResponseOperacion> EliminarCampaniaCentros(int idCampania)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<ResponseOperacion>(
                "usp_eliminar_campania_centros",
                new { id_campania_in = idCampania },
                commandType: CommandType.StoredProcedure
            );
            return result ?? new ResponseOperacion { CodRespuesta = 0, NuevoId = 0 };
        }

        // Insertar personal asignado
        public async Task<ResponseOperacion> InsertarCampaniaPersonal(int idCampania, int idPersonal)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<ResponseOperacion>(
                "usp_insertar_campania_personal",
                new { id_campania_in = idCampania, id_personal_visita = idPersonal },
                commandType: CommandType.StoredProcedure
            );
            return result ?? new ResponseOperacion { CodRespuesta = 0, NuevoId = 0 };
        }

        public async Task<ResponseOperacion> EliminarCampaniaPersonal(int idCampania)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<ResponseOperacion>(
                "usp_eliminar_campania_personal",
                new { id_campania_in = idCampania },
                commandType: CommandType.StoredProcedure
            );
            return result ?? new ResponseOperacion { CodRespuesta = 0, NuevoId = 0 };
        }

        // Insertar producto vinculado
        public async Task<ResponseOperacion> InsertarCampaniaProducto(int idCampania, int idProducto)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<ResponseOperacion>(
                "usp_insertar_campania_productos",
                new { id_campania_in = idCampania, id_producto_in = idProducto },
                commandType: CommandType.StoredProcedure
            );
            return result ?? new ResponseOperacion { CodRespuesta = 0, NuevoId = 0 };
        }

        public async Task<ResponseOperacion> EliminarCampaniaProductos(int idCampania)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<ResponseOperacion>(
                "usp_eliminar_campania_productos",
                new { id_campania_in = idCampania },
                commandType: CommandType.StoredProcedure
            );
            return result ?? new ResponseOperacion { CodRespuesta = 0, NuevoId = 0 };
        }

        // Insertar objetivos
        public async Task<ResponseOperacion> InsertarCampaniaObjetivo(
            int idCampania,
            string descripcion,
            int idTipoObjetivo,
            decimal meta,
            string unidad)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<ResponseOperacion>(
                "usp_insertar_campania_objetivos",
                new
                {
                    id_campania_in = idCampania,
                    descripcion_in = descripcion,
                    id_tipo_objetivo_in = idTipoObjetivo,
                    meta_in = meta,
                    unidad_in = unidad
                },
                commandType: CommandType.StoredProcedure
            );
            return result ?? new ResponseOperacion { CodRespuesta = 0, NuevoId = 0 };
        }

        public async Task<ResponseOperacion> EliminarCampaniaObjetivos(int idCampania)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<ResponseOperacion>(
                "usp_eliminar_campania_objetivos",
                new { id_campania_in = idCampania },
                commandType: CommandType.StoredProcedure
            );
            return result ?? new ResponseOperacion { CodRespuesta = 0, NuevoId = 0 };
        }

        public async Task<ResponseOperacion> EliminarCampania(int idCampania)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<ResponseOperacion>(
                "usp_eliminar_campania",
                new { id_campania_in = idCampania },
                commandType: CommandType.StoredProcedure
            );
            return result ?? new ResponseOperacion { CodRespuesta = 0, NuevoId = 0 };
        }


        /* CONSULTAS */



        // Consultar personal asignado
        public async Task<IEnumerable<CampaniaPersonalDto>> ConsultarCampaniaPersonalAsync(int idCampania)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryAsync<CampaniaPersonalDto>(
                "usp_consultar_campania_personal",
                new { id_campania_in = idCampania },
                commandType: CommandType.StoredProcedure
            );

            return result ?? Enumerable.Empty<CampaniaPersonalDto>();
        }

        // Consultar productos vinculados
        public async Task<IEnumerable<CampaniaProductoDto>> ConsultarCampaniaProductosAsync(int idCampania)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryAsync<CampaniaProductoDto>(
                "usp_consultar_campania_productos",
                new { id_campania_in = idCampania },
                commandType: CommandType.StoredProcedure
            );

            return result ?? Enumerable.Empty<CampaniaProductoDto>();
        }

        // Consultar objetivos vinculados
        public async Task<IEnumerable<CampaniaObjetivoDto>> ConsultarCampaniaObjetivosAsync(int idCampania)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryAsync<CampaniaObjetivoDto>(
                "usp_consultar_campania_objetivos",
                new { id_campania_in = idCampania },
                commandType: CommandType.StoredProcedure
            );

            return result ?? Enumerable.Empty<CampaniaObjetivoDto>();
        }

        public async Task<ConsultaCampaniaDTO> ConsultarCampaniasAsync(
           int idCampania,
           int idTipoProyecto,
           int idEstadoCamp,
           string? fechaInicio,
           string? fechaFin)
        {
            // === Preparación de fechas ===
            string[] fechaInicioA = fechaInicio.Split('/');
            string[] fechaFinalA = fechaFin.Split('/');

            if (fechaInicioA[0].Length == 1) fechaInicioA[0] = "0" + fechaInicioA[0];
            if (fechaInicioA[1].Length == 1) fechaInicioA[1] = "0" + fechaInicioA[1];
            if (fechaFinalA[0].Length == 1) fechaFinalA[0] = "0" + fechaFinalA[0];
            if (fechaFinalA[1].Length == 1) fechaFinalA[1] = "0" + fechaFinalA[1];

            fechaInicio = string.Join("/", fechaInicioA);
            fechaFin = string.Join("/", fechaFinalA);

            DateTime fechaInicio_in = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime fechaFin_in = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            using var connection = CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "usp_consultar_campania",
                new
                {
                    id_campania_in = idCampania,
                    id_tipo_proyecto_in = idTipoProyecto,
                    id_estado_camp_in = idEstadoCamp,
                    fecha_inicio_in = fechaInicio_in,
                    fecha_fin_in = fechaFin_in
                },
                commandType: CommandType.StoredProcedure
            );

            var campanias = await multi.ReadAsync<CampaniaListaDTO>();
            var cantidades = await multi.ReadAsync<CantidadesCampDTO>();

            // En caso de que el SP devuelva solo un resultset (por seguridad)
            if (cantidades == null)
                cantidades = Enumerable.Empty<CantidadesCampDTO>();

            return new ConsultaCampaniaDTO
            {
                Campanias = campanias ?? Enumerable.Empty<CampaniaListaDTO>(),
                Cantidades = cantidades
            };
        }

        public async Task<IEnumerable<CampaniaCentroDto>> ConsultarCampaniaCentrosAsync(int idCampania)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryAsync<CampaniaCentroDto>(
                "usp_consultar_campania_centros",
                new { id_campania_in = idCampania },
                commandType: CommandType.StoredProcedure
            );

            return result ?? Enumerable.Empty<CampaniaCentroDto>();
        }


    }
}

