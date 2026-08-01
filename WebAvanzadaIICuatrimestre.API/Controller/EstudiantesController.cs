using Microsoft.AspNetCore.Mvc;
using WebAvanzadaIICuatrimestre.BLL.Dtos;
using WebAvanzadaIICuatrimestre.BLL.Services.Estudiante;

namespace WebAvanzadaIICuatrimestre.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudiantesController : ControllerBase
    {
        private readonly IEstudianteServicio _estudianteServicio;

        public EstudiantesController(IEstudianteServicio estudianteServicio)
        {
            _estudianteServicio = estudianteServicio;
        }

        // GET /api/estudiantes
        [HttpGet]
        public async Task<IActionResult> GetTodos()
            => Ok(await _estudianteServicio.GetEstudiantes());

        // GET /api/estudiantes/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPorId(int id)
            => Ok(await _estudianteServicio.GetEstudianteById(id));

        // POST /api/estudiantes
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] EstudianteDto estudiante)
            => Ok(await _estudianteServicio.CreateEstudiante(estudiante));
    }
}