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
            CreateMap<Asistencia, AsistenciaDTO>();
            CreateMap<AsistenciaDTO, Asistencia>();

            CreateMap<CursoExtra, CursoExtraDTO>();
            CreateMap<CursoExtraDTO, CursoExtra>();

            CreateMap<CursoExtraPrograma, CursoExtraProgramaDTO>();
            CreateMap<CursoExtraProgramaDTO, CursoExtraPrograma>();

            CreateMap<Departamento, DepartamentoDTO>();
            CreateMap<DepartamentoDTO, Departamento>();

            CreateMap<Dia, DiaDTO>();
            CreateMap<DiaDTO, Dia>();

            CreateMap<Docente, DocenteDTO>();
            CreateMap<DocenteDTO, Docente>();

            CreateMap<DocenteIdioma, DocenteIdiomaDTO>();
            CreateMap<DocenteIdiomaDTO, DocenteIdioma>();

            CreateMap<EleccionIdioma, EleccionIdiomaDTO>();
            CreateMap<EleccionIdiomaDTO, EleccionIdioma>();

            CreateMap<Estudiante, EstudianteDTO>();
            CreateMap<EstudianteDTO, Estudiante>();

            CreateMap<Grupo, GrupoDTO>();
            CreateMap<GrupoDTO, Grupo>();

            CreateMap<Grupo, GrupoDTO>();
            CreateMap<Docente, DocenteDTO>();

            CreateMap<Idioma, IdiomaDTO>();
            CreateMap<IdiomaDTO, Idioma>();

            /*  CreateMap<Horario, HorarioDTO>();
              CreateMap<HorarioDTO, Horario>();*/
            CreateMap<Horario, HorarioDTO>()
             .ForMember(dest => dest.Dia, opt => opt.MapFrom(src => src.IdDiaNavigation));

            CreateMap<HorarioGrupo, HorarioGrupoDTO>();
            CreateMap<HorarioGrupoDTO, HorarioGrupo>();

            CreateMap<Idioma, IdiomaDTO>();
            CreateMap<IdiomaDTO, Idioma>();

            CreateMap<Inscripcion, InscripcionDTO>();
            CreateMap<InscripcionDTO, Inscripcion>();

            CreateMap<Modalidad, ModalidadDTO>();
            CreateMap<ModalidadDTO, Modalidad>();

            CreateMap<Modulo, ModuloDTO>();
            CreateMap<ModuloDTO, Modulo>();


            CreateMap<Nivel, NivelDTO>();
            CreateMap<NivelDTO, Nivel>();

            CreateMap<Pais, PaisDTO>();
            CreateMap<PaisDTO, Pais>();

            CreateMap<PlazoNotas, PlazoNotasDTO>();
            CreateMap<PlazoNotasDTO, PlazoNotas>();

            CreateMap<Persona, PersonaDTO>();
            CreateMap<PersonaDTO, Persona>();

            CreateMap<Programa, ProgramaDTO>();
            CreateMap<ProgramaDTO, Programa>();

            CreateMap<ProgramaIdioma, ProgramaIdiomaDTO>();
            CreateMap<ProgramaIdiomaDTO, ProgramaIdioma>();

            CreateMap<Provincia, ProvinciaDTO>();
            CreateMap<ProvinciaDTO, Provincia>();

            CreateMap<Registro, RegistroDTO>()
                .ForMember(dest => dest.FechaReprobado, opt => opt.MapFrom(src => src.FechaReprobado))
                .ForMember(dest => dest.EstaCongelado, opt => opt.MapFrom(src => src.EstaCongelado))
                .ForMember(dest => dest.TipoCongelacion, opt => opt.MapFrom(src => src.TipoCongelacion.HasValue ? src.TipoCongelacion.ToString() : null))
                .ReverseMap();
            /*CreateMap<Registro, RegistroDTO>()
                .ForMember(dest => dest.TipoCongelado, opt => opt.MapFrom(src => src.Congelado.HasValue ? src.Congelado.Value.ToString() : null))
                .ForMember(dest => dest.FechaCongelado, opt => opt.MapFrom(src => src.FechaCongelado));*/
            CreateMap<RegistroDTO, Registro>();
            
            CreateMap<TipoAdmision, TipoAdmisionDTO>();
            CreateMap<TipoAdmisionDTO, TipoAdmision>();

            CreateMap<TipoAsistencia, TipoAsistenciaDTO>();
            CreateMap<TipoAsistenciaDTO, TipoAsistencia>();

            CreateMap<Turno, TurnoDTO>();
            CreateMap<TurnoDTO, Turno>();

            CreateMap<Unidad, UnidadDTO>();
            CreateMap<UnidadDTO, Unidad>();         
        }
    }
}
