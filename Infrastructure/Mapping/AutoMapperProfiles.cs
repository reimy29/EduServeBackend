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

            CreateMap<Grupo, GrupoDTO>()
            .ForMember(dest => dest.IdModuloNavigation, opt => opt.MapFrom(src => src.IdModuloNavigation))
            .ForMember(dest => dest.IdDocenteNavigation, opt => opt.MapFrom(src => src.IdDocenteNavigation))
            .ForMember(dest => dest.IdTurnoNavigation, opt => opt.MapFrom(src => src.IdTurnoNavigation))
            .ForMember(dest => dest.IdModalidadNavigation, opt => opt.MapFrom(src => src.IdModalidadNavigation));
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

            CreateMap<Persona, PersonaDTO>();
            CreateMap<PersonaDTO, Persona>();

            CreateMap<Programa, ProgramaDTO>();
            CreateMap<ProgramaDTO, Programa>();

            CreateMap<ProgramaIdioma, ProgramaIdiomaDTO>();
            CreateMap<ProgramaIdiomaDTO, ProgramaIdioma>();

            CreateMap<Provincia, ProvinciaDTO>();
            CreateMap<ProvinciaDTO, Provincia>();

            CreateMap<Registro, RegistroDTO>();
            CreateMap<RegistroDTO, Registro>();
            
            CreateMap<TipoAdmision, TipoAdmisionDTO>();
            CreateMap<TipoAdmisionDTO, TipoAdmision>();

            CreateMap<Turno, TurnoDTO>();
            CreateMap<TurnoDTO, Turno>();


            CreateMap<Unidad, UnidadDTO>();
            CreateMap<UnidadDTO, Unidad>();

            CreateMap<OrganizacionSocial, OrganizacionSocialDTO>();
            CreateMap<OrganizacionSocialDTO, OrganizacionSocial>();      
        }
    }
}
