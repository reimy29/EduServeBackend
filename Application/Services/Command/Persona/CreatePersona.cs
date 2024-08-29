using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Models;
using MediatR;
//using System.ComponentModel.DataAnnotations;

namespace EduServer_Plataform.Application.Services.Command.Persona
{
    public class CreatePersona : IRequest<PersonaUserResponseDTO>
    {
        //public string NombreCompleto { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Celular { get; set; }
        public string? Correo { get; set; }
        public string? Ci { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public Guid IdDepartamento { get; set; }
        public Guid? IdProvincia { get; set; }
        public string Sexo { get; set; }
        public DateTime? AnioAdmision { get; set; }
        //public string Usuarioid { get; set; }
    }
}
