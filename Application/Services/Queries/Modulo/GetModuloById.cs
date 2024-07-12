using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Modulo
{
    public class GetModuloById : IRequest<List<object>>
    {
        public Guid IdModulo { get; set; }
    }
}
