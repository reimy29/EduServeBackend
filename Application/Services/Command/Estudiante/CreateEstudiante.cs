using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class CreateEstudiante:IRequest<int>
    {
        public Guid? IdPersona { get; set; }
        public Guid? IdPrograma { get; set; }
    }
}
