using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Provincia
{
    public class UpdateProvincia : IRequest<ProvinciaDTO>
    {
        public Guid IdProvincia { get; set; }
        public string? Nombre { get; set; }
        public Guid? IdDepartamento { get; set; }
    }
}
