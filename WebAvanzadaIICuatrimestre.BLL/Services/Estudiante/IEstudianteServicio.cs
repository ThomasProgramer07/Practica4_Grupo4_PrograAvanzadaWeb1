using System.Collections.Generic;
using System.Threading.Tasks;
using WebAvanzadaIICuatrimestre.BLL.Dtos;

namespace WebAvanzadaIICuatrimestre.BLL.Services.Estudiante
{
    public interface IEstudianteServicio
    {
        Task<Respuesta<List<EstudianteDto>>> GetEstudiantes();
        Task<Respuesta<EstudianteDto?>> GetEstudianteById(int id);
        Task<Respuesta<EstudianteDto>> CreateEstudiante(EstudianteDto estudiante);
    }
}