namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class EstudianteExcelDTO
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string? Ci { get; set; }
        public string? Correo { get; set; }
        public string Celular { get; set; }
        public string Sexo { get; set; }
        public DateTime? AnioAdmision { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public Guid IdDepartamento { get; set; }
        public Guid? IdProvincia { get; set; }
        public Guid IdTipoAdmision { get; set; }
        public string? OrganizacionSocial { get; set; }
        public int? Credito { get; set; }
    }
}
