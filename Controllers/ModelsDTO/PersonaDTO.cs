namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class PersonaDTO
    {
        public string NombreCompleto { get; set; }

        public string? Ci { get; set; }

        public string? Correo { get; set; }

        public string? Celular { get; set; }
        public DateTime? AnioAdmision { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public Guid? IdDepartamento { get; set; }
        public Guid? IdProvincia { get; set; }
        public string Sexo { get; set; }
        public string? Usuarioid { get; set; }
    }
}
