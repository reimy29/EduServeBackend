using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Models;

namespace EduServer_Plataform.Infrastructure.Mapping
{
    public class AutoMapperProfiles:Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<AsistenciaEstudiante,AsistenciaEstudianteDTO>();

            CreateMap<Calificacion,CalificacionDTO>();

            CreateMap<Categoria,CategoriaDTO>();

            CreateMap<DetallePago,DetallePagoDTO>();

            CreateMap<Docente, DocenteDTO>();
            CreateMap<DocenteDTO, Docente>();

            CreateMap<Estudiante, EstudianteDTO>();
            CreateMap<EstudianteDTO, Estudiante>();

            CreateMap<Fecha, FechaDTO>();

            CreateMap<Materia, MateriaDTO>();
            CreateMap<MateriaDTO,Materia>();

            CreateMap<Matricula, MatriculaDTO>();

            CreateMap<Nota, NotaDTO>();

            CreateMap<Pago, PagoDto>();
            CreateMap<PagoDto, Pago>();

            CreateMap<Persona, PersonaDTO>();
            CreateMap<PersonaDTO, Persona>();

            CreateMap<Programa, ProgramaDTO>();

            CreateMap<RegDocenteMateria, RegDocenteMateriaDTO>();

            CreateMap<RegEstudianteMateria, RegEstudianteMateriaDTO>();
        }
    }
}
