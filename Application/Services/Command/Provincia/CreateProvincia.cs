using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Provincia
{
    public class CreateProvincia : IRequest<ProvinciaDTO>
    {
        public string Nombre { get; set; }
        public Guid IdDepartamento { get; set; }
        
    }
}
