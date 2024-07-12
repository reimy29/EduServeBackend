using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Models;

namespace EduServer_Plataform.Infrastructure.Mapping
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Docente, DocenteDTO>();
            CreateMap<DocenteDTO, Docente>();

            CreateMap<DocenteIdioma, DocenteIdiomaDTO>();
            CreateMap<DocenteIdiomaDTO, DocenteIdioma>();

            CreateMap<Estudiante, EstudianteDTO>();
            CreateMap<EstudianteDTO, Estudiante>();


            CreateMap<Idioma, IdiomaDTO>();
            CreateMap<IdiomaDTO, Idioma>();


            CreateMap<Modulo, ModuloDTO>();
            CreateMap<ModuloDTO, Modulo>();


            CreateMap<Persona, PersonaDTO>();
            CreateMap<PersonaDTO, Persona>();

            CreateMap<Programa, ProgramaDTO>();

            CreateMap<Registro, RegistroDTO>();
            CreateMap<RegistroDTO, Registro>();


        }
    }
}
