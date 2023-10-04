using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Categoria
{
    public class CreateCategoria:IRequest<int>
    {
        public string Descripcion { get; set; }
        public string Nombre { get; set; }
        public string PrecioMensualidad { get; set; }
    }
}
