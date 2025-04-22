using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;
using System;
using System.Collections.Generic;

namespace EduServer_Plataform.Application.Services.Queries.Grupo
{
    public class GetAllGruposByDocente : IRequest<List<GrupoDTO>>
    {
        public Guid IdDocente { get; set; }
    }
}