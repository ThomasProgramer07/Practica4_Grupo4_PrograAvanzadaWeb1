using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAvanzadaIICuatrimestre.BLL.Dtos;
using WebAvanzadaIICuatrimestre.DAL.Repositorios.Generico;

namespace WebAvanzadaIICuatrimestre.BLL.Services.Estudiante
{
    public class EstudianteServicio : IEstudianteServicio
    {
        private readonly IRepositorioGenerico<DAL.Entidades.Estudiante> _estudianteRepositorio;
        private readonly IMapper _mapper;

        public EstudianteServicio(IRepositorioGenerico<DAL.Entidades.Estudiante> estudianteRepositorio, IMapper mapper)
        {
            _estudianteRepositorio = estudianteRepositorio;
            _mapper = mapper;
        }

        public async Task<Respuesta<List<EstudianteDto>>> GetEstudiantes()
        {
            var respuesta = new Respuesta<List<EstudianteDto>>();
            var list = await _estudianteRepositorio.ObtenerTodosAsync(asNoTracking: true);
            respuesta.Dato = _mapper.Map<List<EstudianteDto>>(list);
            return respuesta;
        }

        public async Task<Respuesta<EstudianteDto?>> GetEstudianteById(int id)
        {
            var respuesta = new Respuesta<EstudianteDto?>();
            var entity = await _estudianteRepositorio.ObtenerPorIdAsync(id, asNoTracking: true);
            if (entity == null)
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "Estudiante no encontrado";
                respuesta.codigo = 404;
                respuesta.Dato = null;
                return respuesta;
            }
            respuesta.Dato = _mapper.Map<EstudianteDto>(entity);
            return respuesta;
        }

        public async Task<Respuesta<EstudianteDto>> CreateEstudiante(EstudianteDto estudiante)
        {
            var respuesta = new Respuesta<EstudianteDto>();

            if (string.IsNullOrWhiteSpace(estudiante.Nombre))
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "El nombre es requerido";
                respuesta.codigo = 1;
                return respuesta;
            }

            if (string.IsNullOrWhiteSpace(estudiante.Identificacion))
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "La identificación es requerida";
                respuesta.codigo = 2;
                return respuesta;
            }

            var entity = _mapper.Map<DAL.Entidades.Estudiante>(estudiante);
            _estudianteRepositorio.AgregarAsync(entity);
            if (!await _estudianteRepositorio.SaveChangesAsync())
            {
                respuesta.esCorrecto = false;
                respuesta.mensaje = "No se pudo crear el estudiante";
                respuesta.codigo = 4;
                return respuesta;
            }

            respuesta.Dato = _mapper.Map<EstudianteDto>(entity); // ya trae el Id asignado
            return respuesta;
        }
    }
}