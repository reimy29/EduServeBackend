using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class DeleteEstudianteHandler : IRequestHandler<DeleteEstudiante, int>
    {

        private readonly eduserverContext _context;

        public DeleteEstudianteHandler(eduserverContext context)
        {
            _context = context;
        }

        public class ValidaEstudiante : AbstractValidator<DeleteEstudiante>
        {
            public ValidaEstudiante()
            {
<<<<<<< HEAD
                RuleFor(x => x.IdEstudiante).NotEmpty().WithMessage("El campo codigo no puede estar vacio");
=======
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El campo codigo no puede estar vacio");
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            }
        }


        public async Task<int> Handle(DeleteEstudiante request, CancellationToken cancellationToken)
        {
            var est = await _context
                    .Estudiante
<<<<<<< HEAD
                    .FindAsync(request.IdEstudiante);
=======
                    .FindAsync(request.IdPersona);
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763

            if (est == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "El estudiante no existe" });
            }

            _context.Remove(est);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha logrado editar los datos, verifique que sea correcto" });
        }
    }
}
