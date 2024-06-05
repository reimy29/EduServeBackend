using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Categoria
{
    public class UpdateCategoria : IRequest<int>
    {
        public Guid IdCategoria { get; set; }
        public string Descripcion { get; set; }
        public string Nombre { get; set; }
        public int? PrecioMensualidad { get; set; }
    }
}
