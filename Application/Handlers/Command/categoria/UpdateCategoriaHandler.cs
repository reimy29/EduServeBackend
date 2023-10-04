using EduServer_Plataform.Application.Services.Command.Categoria;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.categoria
{
    public class UpdateCategoriaHandler : IRequestHandler<UpdateCategoria, int>
    {
        private readonly eduserverContext _context;

        public UpdateCategoriaHandler(eduserverContext context)
        {
            _context = context;
        }

        public class ValidaCategoria : AbstractValidator<UpdateCategoria>
        {
            public ValidaCategoria()
            {
                RuleFor(x => x.Descripcion).NotEmpty().WithMessage("El campo descripcion no puede estar vacio");
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("El campo nombre no puede estar vacio");
                RuleFor(x => x.PrecioMensualidad).NotEmpty().WithMessage("El campo precio no puede estar vacio");
            }
        }

        public async Task<int> Handle(UpdateCategoria request, CancellationToken cancellationToken)
        {
            var cat = await _context.Categoria.FindAsync(request.IdCategoria);
            if (cat == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "Los datos de la categoria son inexistentes" });
            }

            cat.Descripcion = request.Descripcion ?? cat.Descripcion;
            cat.Nombre = request.Nombre ?? cat.Nombre;
            cat.PrecioMensualidad = request.PrecioMensualidad ?? cat.PrecioMensualidad;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha actualizado los datos de la categoria" });
        }
    }
}
