using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Persona
{
    public class CreatePersona:IRequest<Guid>
    {
        public string NombreCompleto { get; set; }
        public long Celular { get; set; }
        public string Correo { get; set; }
        public string Ci { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Departamento { get; set; }
        public string Sexo { get; set; }
        public DateTime? AnioAdmision { get; set; }
        public string? Usuario { get; set; }
    }
}
