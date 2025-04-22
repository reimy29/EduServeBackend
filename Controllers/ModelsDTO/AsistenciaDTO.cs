using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class AsistenciaDTO : BaseEntity
    {
        public Guid IdAsistencia { get; set; }
        public DateTime FechaAsistencia { get; set; }
        public Guid IdTipoAsistencia { get; set; }
        public Guid IdRegistro { get; set; }
        public IdiomaDTO Idioma { get; set; }
        public ModuloDTO Modulo { get; set; }
        public DocenteDTO Docente { get; set; }
        public EstudianteDTO Estudiante { get; set; }
    }
}
