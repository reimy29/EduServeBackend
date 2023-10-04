using EduServer_Plataform.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class EstudianteDTO
    {
        public Guid? IdPersona { get; set; }
        public Guid? IdPrograma { get; set; }
        public string CodEstudiante { get; set; }
    }
}
