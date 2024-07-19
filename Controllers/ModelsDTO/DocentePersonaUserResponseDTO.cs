namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class DocentePersonaUserResponseDTO
    {
        public UsuarioDto Usuario { get; set; }
        public PersonaDTO Persona { get; set; }
        public DocenteDTO Docente { get; set; }      
        public DepartamentoDTO Departamento { get; set; }
        public ProvinciaDTO? Provincia { get; set; }
    }
}
