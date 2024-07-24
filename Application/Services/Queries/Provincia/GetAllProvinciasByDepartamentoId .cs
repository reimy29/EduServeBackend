using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;
using System;
using System.Collections.Generic;

namespace EduServer_Plataform.Application.Services.Queries.Provincia
{
    public class GetAllProvinciasByDepartamentoId : IRequest<List<ProvinciaDTO>>
    {
        public Guid? IdDepartamento { get; set; }
    }
}
