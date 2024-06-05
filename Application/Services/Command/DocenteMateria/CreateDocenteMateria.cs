using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteMateria
{
    public class CreateDocenteMateria : IRequest<int>
    {
        public string CodDocente { get; set; }
        public string? CuentaZoom { get; set; }
        public string? Contraseña { get; set; }
        public DateTime HoraFin { get; set; }
        public DateTime HoraInicio { get; set; }
        public Guid IdGrupo { get; set; }
        public Guid IdMateria { get; set; }
        public Guid IdPersonalApoyo { get; set; }
    }
}
