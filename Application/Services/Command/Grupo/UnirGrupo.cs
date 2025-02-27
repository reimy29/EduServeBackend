using MediatR;
using System;

namespace EduServer_Plataform.Application.Services.Command.Grupo
{
    public class UnirGrupo : IRequest<bool>
    {
        public Guid Grupo1Id { get; set; } // Primer grupo seleccionado
        public Guid Grupo2Id { get; set; } // Segundo grupo seleccionado
    }
}

