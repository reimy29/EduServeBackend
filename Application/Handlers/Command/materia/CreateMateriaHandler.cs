using EduServer_Plataform.Application.Services.Command.Materia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Materia;
using EduServer_Plataform.Infrastructure.Helpers;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.materia
{
    public class CreateMateriaHandler : IRequestHandler<CreateMateria, long>
    {

        private readonly IMateria _materiarepository;

        public CreateMateriaHandler(IMateria materiarepository)
        {
            _materiarepository = materiarepository;
        }


        public async Task<long> Handle(CreateMateria request, CancellationToken cancellationToken)
        {
            var tipo = new MateriaDTO
            {
                Codigo = request.codigo.ToUpper(),
                Nombre = request.nombre,
                IdModulo = request.IdModulo
            };

            var resultado = await _materiarepository.RegisterMateria(tipo);


            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo registrar la materia" });
        }
    }
}
