using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Modulo
{
    public class UpdateModulo : IRequest<int>
    {
        public Guid IdModulo { get; set; }
        public string Mes { get; set; }
        public string Semestre { get; set; }
        public string Anio { get; set; }
    }
}
