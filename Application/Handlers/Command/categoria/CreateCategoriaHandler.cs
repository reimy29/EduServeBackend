using EduServer_Plataform.Application.Services.Command.Categoria;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Categoria;
using EduServer_Plataform.Infrastructure.Helpers;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.categoria
{
    public class CreateCategoriaHandler : IRequestHandler<CreateCategoria, int>
    {
        private readonly ICategoria _categoriarepository;

        public CreateCategoriaHandler(ICategoria categoriareporitory)
        {
            _categoriarepository = categoriareporitory;
        }
        public async Task<int> Handle(CreateCategoria request, CancellationToken cancellationToken)
        {
            var categoria = new CategoriaDTO
            {
                Descripcion = request.Descripcion,
                Nombre = request.Nombre,
                PrecioMensualidad = request.PrecioMensualidad
            };

            var resultado = await _categoriarepository.Register(categoria);


            if (resultado > 0)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Error, no se ha logrado registrar la categoria, intente nuevamente" });
        }
    }
}
