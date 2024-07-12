using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Provincia
{
    public class CreateProvincia : IRequest<Guid>
    {
        public string NombreProvincia { get; set; }
        public Guid? IdDepartamento { get; set; }
        
    }
}
