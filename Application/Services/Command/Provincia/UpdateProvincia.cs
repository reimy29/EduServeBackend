using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Provincia
{
    public class UpdateProvincia : IRequest<int>
    {
        public long IdProvincia { get; set; }
        public string? NombreProvincia { get; set; }
    }
}
