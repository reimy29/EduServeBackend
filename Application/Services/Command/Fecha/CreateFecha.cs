using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Fecha
{
    public class CreateFecha : IRequest<int>
    {
        public string Modulo { get; set; }
        public string Semestre { get; set; }
        public string Anio { get; set; }
    }
}
