using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Idioma
{
    public class UpdateIdioma : IRequest<IdiomaDTO>
    {
        public Guid? IdIdioma { get; set; }
        public string? Nombre { get; set; }
        public string? Sigla { get; set; }

    }
}
