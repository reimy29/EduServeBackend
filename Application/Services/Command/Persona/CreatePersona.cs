using MediatR;
//using System.ComponentModel.DataAnnotations;

namespace EduServer_Plataform.Application.Services.Command.Persona
{
    public class CreatePersona : IRequest<Guid>
    {
        //[Required(ErrorMessage = "El nombre completo es obligatorio.")]
        public string NombreCompleto { get; set; }
<<<<<<< HEAD
        public long Celular { get; set; }
        public string? Correo { get; set; }
        public string? Ci { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public Guid IdDepartamento { get; set; }
        public Guid? IdProvincia { get; set; }
        public string Sexo { get; set; }
        public DateTime? AnioAdmision { get; set; }
        public string Usuarioid { get; set; }
=======

        public string? Ci { get; set; }

        public string? Correo { get; set; }

        //[Required(ErrorMessage = "El celular es obligatorio.")]
        public string Celular { get; set; }
        public DateTime? AnioAdmision { get; set; }

        //[Required(ErrorMessage = "El sexo es obligatorio.")]
        public string Sexo { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        //[Required(ErrorMessage = "El departamento ID es obligatorio.")]
        public Guid Departamentoid { get; set; }

        //[Required(ErrorMessage = "El usuario ID es obligatorio.")]
        public string Usuarioid { get; set; }
        //[Required(ErrorMessage = "La provincia ID es obligatoria.")]
        public Guid? Provinciaid { get; set; }
       
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
