using EduServer_Plataform.Application.Services.Command.DocenteMateria;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.DocenteMateria;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.DocenteMateria
{
    public class CreateDocenteMateriaHandler : IRequestHandler<CreateDocenteMateria, int>
    {

        private readonly IDocenteMateria _docenterepository;

        public CreateDocenteMateriaHandler(IDocenteMateria docenteMateria)
        {
            _docenterepository = docenteMateria;
        }

        public async Task<int> Handle(CreateDocenteMateria request, CancellationToken cancellationToken)
        {
            var docenteMateria = new RegDocenteMateriaDTO
            {
                CodDocente = request.CodDocente,
                IdFecha = request.IdFecha,
                IdMateria = request.IdMateria
            };

            var resultado = await _docenterepository.RegisterDocenteMateria(docenteMateria);

            if (resultado > 0)
            {
                return resultado;
            }

            throw new Exception("No se pudo registrar el tipo de asistencia");
        }
    }
}
