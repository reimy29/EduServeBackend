using EduServer_Plataform.Application.Services.Command.EstudianteMateria;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.EstudianteMateria;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.EstudianteMateria
{
    public class CreateEstudianteMateriaHandler : IRequestHandler<CreateEstudianteMateria, int>
    {
        private readonly IEstudianteMateria _estudiantemateriarepository;

        public CreateEstudianteMateriaHandler(IEstudianteMateria estudiantemateriarepository)
        {
            _estudiantemateriarepository = estudiantemateriarepository;
        }

        public async Task<int> Handle(CreateEstudianteMateria request, CancellationToken cancellationToken)
        {
            var estudianteMateria = new RegEstudianteMateriaDTO
            {
                CodEstudiante = request.CodEstudiante,
                IdMateria = request.IdMateria,
                IdRegDocMat = request.IdRegDocMat
            };

            var resultado = await _estudiantemateriarepository.RegisterEstudianteMateria(estudianteMateria);


            if (resultado > 0)
            {
                return resultado;
            }

            throw new Exception("No se pudo registrar el tipo de asistencia");
        }
    }
}
