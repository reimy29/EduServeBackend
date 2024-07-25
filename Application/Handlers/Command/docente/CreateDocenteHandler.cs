using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docente
{
    public class CreateDocenteHandler : IRequestHandler<CreateDocente, DocenteDTO>
    {
        private readonly IDocente _docenterepository;
        private readonly eduserverContext _context;
        private readonly UserManager<UserValidate> _userManager;

        public CreateDocenteHandler(IDocente docenterepository, eduserverContext context, UserManager<UserValidate> userManager)
        {
            _docenterepository = docenterepository;
            _context = context;
            _userManager = userManager;
        }

        public class ValidaDocente : AbstractValidator<CreateDocente>
        {
            public ValidaDocente()
            {
                RuleFor(x => x.IdPersona).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("El campo es obligatorio").WithMessage("El identificador no es válido");
            }         
        }

        public async Task<DocenteDTO> Handle(CreateDocente request, CancellationToken cancellationToken)
        {        
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var docente = new DocenteDTO
                {
                    IdPersona = request.IdPersona,
                    Cv = request.Cv,
                };
                var nuevoDocente = await _docenterepository.RegisterDocente(docente, cancellationToken);
                if (nuevoDocente == null)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del docente, verifique que los datos enviados sean validos" });
                }

                var persona = await _context.Persona.FindAsync(new object[] { request.IdPersona }, cancellationToken);
                if (persona == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { message = "Persona no encontrada" });
                }

                var usuarioId = persona.Usuarioid;

                var usuario = await _userManager.FindByIdAsync(usuarioId);
                if (usuario == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { message = "Usuario no encontrado" });
                }

                var resultado = await _userManager.AddToRoleAsync(usuario, "DOC");
                if (!resultado.Succeeded)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo agregar el rol de docente al usuario" });
                }
                await transaction.CommitAsync(cancellationToken);

                return nuevoDocente;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
