using EduServer_Plataform.Application.Services.Command.Categoria;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.categoria
{
    public class DeleteCategoriaHandler:IRequestHandler<DeleteCategoria,int>
    {
        private readonly eduserverContext _context;

        public DeleteCategoriaHandler(eduserverContext context)
        {
            _context = context;
        }


        public class ValidaCategoria : AbstractValidator<DeleteCategoria>
        {
            public ValidaCategoria()
            {
                RuleFor(x => x.idCategoria).NotEmpty().WithMessage("El campo codigo no puede estar vacio");
            }
        }

        public async Task<int> Handle(DeleteCategoria request, CancellationToken cancellationToken)
        {
            var categoria = await _context
                    .Categoria
                    .FindAsync(request.idCategoria);

            if (categoria == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No existe informacion de esta categoria" });
            }

            _context.Remove(categoria.IdCategoria);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "ha ocurrido un error al eliminar los datos de la categoria, intente nuevamente" });
        }
    }
}
