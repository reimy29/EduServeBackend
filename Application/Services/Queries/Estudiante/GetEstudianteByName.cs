using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;
using System.Collections.Generic;

namespace EduServer_Plataform.Application.Services.Queries.Estudiante
{
    public class GetEstudianteByName : IRequest<List<object>>
    {
        public string? nombreCompleto { get; set; }
    }
}
