namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class GrupoDTO
    {
        public Guid IdGrupo { get; set; }
        public string GrupoNombre { get; set; }
        public string Cupos { get; set; }
        public string CuentaZoom { get; set; }
        public string Contraseña { get; set; }
        public string? NombreAuxiliar { get; set; }
        public string? CelularAuxiliar { get; set; }
        public Guid IdModulo { get; set; }
        public Guid IdPersona { get; set; }
        public Guid IdModalidad { get; set; }
    }
}
