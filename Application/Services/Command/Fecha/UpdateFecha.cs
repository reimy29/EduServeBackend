using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Fecha
{
    public class UpdateFecha : IRequest<int>
    {
        public int IdFecha { get; set; }
        public string? modulo { get; set; }
        public string? semestre { get; set; }
        public string? anio { get; set; }

    }
}
