using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Materia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Materia;
using EduServer_Plataform.Models;
using MediatR;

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
                Nombre = request.nombre
            };

            var resultado = await _materiarepository.RegisterMateria(tipo);


            if (resultado > 0)
            {
                return resultado;
            }

            throw new Exception("No se pudo registrar el tipo de asistencia");
        }
    }
}
