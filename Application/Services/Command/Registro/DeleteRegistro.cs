using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Registro
{
    public class DeleteRegistro : IRequest<int>
    {
        public Guid IdRegistro { get; set; }
    }
}
