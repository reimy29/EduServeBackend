using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Registro
{
    public class UpdateRegistro : IRequest<int>
    {
        public Guid IdRegistro { get; set; }
        public string? Descripcion { get; set; }
        public bool? Inscrito { get; set; }
        public int? Nota { get; set; }
    }
}
