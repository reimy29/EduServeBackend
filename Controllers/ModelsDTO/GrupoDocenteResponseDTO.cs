namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class GrupoDocenteResponseDTO
    {
        //public GrupoDTO Grupo { get; set; }
        //public string NombreCompletoDocente { get; set; }
        //public string UsernameDocente { get; set; }
        public DocenteDTO Docente { get; set; }
        public ModuloDTO Modulo { get; set; }
        public ModalidadDTO Modalidad { get; set; }
        public TurnoDTO Turno { get; set; }
    }
}
