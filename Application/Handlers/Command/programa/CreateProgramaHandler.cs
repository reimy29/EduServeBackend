using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programa
{
    public class CreateProgramaHandler : IRequestHandler<CreatePrograma, Guid>
    {
        private readonly IPrograma _programarepository;

        public CreateProgramaHandler(IPrograma programarepository)
        {
            _programarepository = programarepository;
        }
        public class ValidaPrograma : AbstractValidator<CreatePrograma>
        {
            public ValidaPrograma()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre no se puede envia un campo vacio");
                RuleFor(x => x.Duracion).NotEmpty().WithMessage("Ingrese la duracion del programa no puede ir un campo vacio");
                RuleFor(x => x.TotalPrecio).NotEmpty().WithMessage("Ingrese el precio del programa, no se puede envia un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreatePrograma request, CancellationToken cancellationToken)
        {

<<<<<<< HEAD
            var dt = new DataTable();
            dt.Columns.Add("categoria", typeof(Guid));
            dt.Columns.Add("nombre", typeof(string));
            dt.Columns.Add("fechaInicio", typeof(DateTime));
            dt.Columns.Add("fechaFin", typeof(DateTime));

            /*foreach (var item in request.listPrograma)
            {
                dt.Rows.Add(item.IdCategoria, item.Nombre, item.FechaInicio, item.FechaFin);
            }*/
=======
            var programa = new ProgramaDTO
            {
                Nombre = request.Nombre,
                Duracion = request.Duracion,
                TotalPrecio = request.TotalPrecio
            };
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763

            var resultado = await _programarepository.RegisterPrograma(programa, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del programa, verifique que los datos enviados sean validos" });
        }


    }
}
