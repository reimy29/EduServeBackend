using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Modulo
{
    public class UpdateModulo : IRequest<ModuloDTO>
    {
        public Guid? IdModulo { get; set; }
        public string? Sigla { get; set; }   
        public string? Nombre { get; set; }
        public string? Estado { get; set; }
        //public DateTime? FechaInicio { get; set; }
        //public DateTime? FechaFin { get; set; }
        public Guid? IdIdioma { get; set; }
        public Guid? IdNivel { get; set; }

    }
}
