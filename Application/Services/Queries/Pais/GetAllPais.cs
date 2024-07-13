using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;
using System.Collections.Generic;

namespace EduServer_Plataform.Application.Services.Queries.Pais
{
    public class GetAllPais : IRequest<List<PaisDTO>>
    {
    }
}
