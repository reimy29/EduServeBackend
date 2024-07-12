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
<<<<<<< HEAD
=======
            CreateMap<CursoExtra, CursoExtraDTO>();
            CreateMap<CursoExtraDTO, CursoExtra>();

            CreateMap<CursoExtraPrograma, CursoExtraProgramaDTO>();
            CreateMap<CursoExtraProgramaDTO, CursoExtraPrograma>();

            CreateMap<Departamento, DepartamentoDTO>();
            CreateMap<DepartamentoDTO, Departamento>();

            CreateMap<Dia, DiaDTO>();
            CreateMap<DiaDTO, Dia>();

>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            CreateMap<Docente, DocenteDTO>();
            CreateMap<DocenteDTO, Docente>();

            CreateMap<DocenteIdioma, DocenteIdiomaDTO>();
            CreateMap<DocenteIdiomaDTO, DocenteIdioma>();
<<<<<<< HEAD
=======

            CreateMap<EleccionIdioma, EleccionIdiomaDTO>();
            CreateMap<EleccionIdiomaDTO, EleccionIdioma>();
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763

            CreateMap<Estudiante, EstudianteDTO>();
            CreateMap<EstudianteDTO, Estudiante>();

            CreateMap<Grupo, GrupoDTO>();
            CreateMap<GrupoDTO, Grupo>();

<<<<<<< HEAD
            CreateMap<Idioma, IdiomaDTO>();
            CreateMap<IdiomaDTO, Idioma>();

=======
            CreateMap<GrupoTurno, GrupoTurnoDTO>();
            CreateMap<GrupoTurnoDTO, GrupoTurno>();

            CreateMap<Horario, HorarioDTO>();
            CreateMap<HorarioDTO, Horario>();

            CreateMap<Idioma, IdiomaDTO>();
            CreateMap<IdiomaDTO, Idioma>();

            CreateMap<Inscripcion, InscripcionDTO>();
            CreateMap<InscripcionDTO, Inscripcion>();

            CreateMap<Modalidad, ModalidadDTO>();
            CreateMap<ModalidadDTO, Modalidad>();
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763

            CreateMap<Modulo, ModuloDTO>();
            CreateMap<ModuloDTO, Modulo>();

<<<<<<< HEAD
=======
            CreateMap<Nivel, NivelDTO>();
            CreateMap<NivelDTO, Nivel>();

            CreateMap<Pais, PaisDTO>();
            CreateMap<PaisDTO, Pais>();
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763

            CreateMap<Persona, PersonaDTO>();
            CreateMap<PersonaDTO, Persona>();

            CreateMap<Programa, ProgramaDTO>();
            CreateMap<ProgramaDTO, Programa>();

<<<<<<< HEAD
=======
            CreateMap<ProgramaIdioma, ProgramaIdiomaDTO>();
            CreateMap<ProgramaIdiomaDTO, ProgramaIdioma>();

            CreateMap<Provincia, ProvinciaDTO>();
            CreateMap<ProvinciaDTO, Provincia>();

>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            CreateMap<Registro, RegistroDTO>();
            CreateMap<RegistroDTO, Registro>();
            
            CreateMap<TipoAdmision, TipoAdmisionDTO>();
            CreateMap<TipoAdmisionDTO, TipoAdmision>();

<<<<<<< HEAD
=======
            CreateMap<Turno, TurnoDTO>();
            CreateMap<TurnoDTO, Turno>();
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763

            CreateMap<Unidad, UnidadDTO>();
            CreateMap<UnidadDTO, Unidad>();
        }
    }
}
