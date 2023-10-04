using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa;
using EduServer_Plataform.Infrastructure.Helpers;
using MediatR;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programa
{
    public class CreateProgramaHandler : IRequestHandler<CreatePrograma, int>
    {
        private readonly IPrograma _programarepository;

        public CreateProgramaHandler(IPrograma programarepository)
        {
            _programarepository = programarepository;
        }


        public async Task<int> Handle(CreatePrograma request, CancellationToken cancellationToken)
        {

            var dt = new DataTable();
            dt.Columns.Add("categoria", typeof(Guid));
            dt.Columns.Add("materia", typeof(Guid));
            dt.Columns.Add("nombre", typeof(string));
            dt.Columns.Add("fechaInicio", typeof(DateTime));
            dt.Columns.Add("fechaFin", typeof(DateTime));

            foreach (var item in request.listPrograma)
            {
                dt.Rows.Add(item.IdCategoria,item.IdMateria,item.Nombre,item.FechaInicio,item.FechaFin);
            }

            var resultado = await _programarepository.RegisterPrograma(dt);

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo registrar el programa" });
        }
    }
}
