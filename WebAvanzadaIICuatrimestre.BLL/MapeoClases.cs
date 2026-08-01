using AutoMapper;

namespace WebAvanzadaIICuatrimestre.BLL
{
    public class MapeoClases : Profile
    {
        public MapeoClases()
        {
            CreateMap<DAL.Entidades.Estudiante, Dtos.EstudianteDto>().ReverseMap();
        }
    }
}