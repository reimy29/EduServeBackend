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
            CreateMap<Actividad, ActividadDTO>();
            CreateMap<ActividadDTO,Actividad>();

            CreateMap<AsistenciaEstudiante, AsistenciaEstudianteDTO>();
            CreateMap<AsistenciaEstudianteDTO, AsistenciaEstudiante>();

            CreateMap<Categoria, CategoriaDTO>();

            CreateMap<DetallePago, DetallePagoDTO>();

            CreateMap<Docente, DocenteDTO>();
            CreateMap<DocenteDTO, Docente>();

            CreateMap<DocenteMateria, DocenteMateriaDTO>();
            CreateMap<DocenteMateriaDTO, DocenteMateria>();

            CreateMap<Estudiante, EstudianteDTO>();
            CreateMap<EstudianteDTO, Estudiante>();


            CreateMap<Materia, MateriaDTO>();
            CreateMap<MateriaDTO, Materia>();

            CreateMap<Matricula, MatriculaDTO>();

            CreateMap<Modulo, ModuloDTO>();
            CreateMap<ModuloDTO, Modulo>();

            CreateMap<Pago, PagoDto>();
            CreateMap<PagoDto, Pago>();

            CreateMap<Persona, PersonaDTO>();
            CreateMap<PersonaDTO, Persona>();

            CreateMap<Programa, ProgramaDTO>();

            CreateMap<RegistroActividad,RegistroActividadDTO>();
            CreateMap<RegistroActividadDTO, RegistroActividad>();

            CreateMap<Registro, RegistroDTO>();
            CreateMap<RegistroDTO, Registro>();

            CreateMap<TipoDTO, Tipo>();
            CreateMap<Tipo, TipoDTO>();

        }
    }
}
