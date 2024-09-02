namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class EstudiantePersonaUserResponseDTO
    {
        public UsuarioDto Usuario { get; set; }
        public PersonaDTO Persona { get; set; }
        public EstudianteDTO Estudiante { get; set; }
        public TipoAdmisionDTO TipoAdmision { get; set; }    
        public DepartamentoDTO Departamento { get; set; }
        public ProvinciaDTO Provincia { get; set; } 
    }
}
