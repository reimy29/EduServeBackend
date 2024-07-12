using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.EleccionIdioma
{
    public class GetEleccionIdiomaId : IRequest<EleccionIdiomaDTO>
    {
        public Guid IdEleccionIdioma { get; set; }
    }
}
