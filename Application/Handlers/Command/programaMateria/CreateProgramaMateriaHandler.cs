using EduServer_Plataform.Application.Services.Command.ProgramaMateria;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaMateria;
using EduServer_Plataform.Infrastructure.Helpers;
using MediatR;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programaMateria
{
    public class CreateProgramaMateriaHandler : IRequestHandler<CreateProgramaMateria, int>
    {
        private readonly IProgramaMateria _programarepository;

        public CreateProgramaMateriaHandler(IProgramaMateria programarepository)
        {
            _programarepository = programarepository;
        }
        public async Task<int> Handle(CreateProgramaMateria request, CancellationToken cancellationToken)
        {
            var dt = new DataTable();
            dt.Columns.Add("idPrograma", typeof(Guid));
            dt.Columns.Add("idMateria", typeof(Guid));

            foreach (var item in request.ListProgramaMateria)
            {
                dt.Rows.Add(item.IdPrograma, item.IdMateria);
            }

            var resultado = await _programarepository.RegisterProgramaMateria(dt);

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro la materia en el programa" });
        }
    }
}
