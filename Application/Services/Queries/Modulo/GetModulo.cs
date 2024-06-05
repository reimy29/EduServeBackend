using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Modulo
{
    public class GetModulo : IRequest<List<object>>
    {
        public string Anio { get; set; }
    }
}
