namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class GrupoDTO
    {
        public Guid IdGrupo { get; set; }
<<<<<<< HEAD
        public string Nombre { get; set; }
        public int Cupos { get; set; }//cupos de tipo int
        public string? CuentaZoom { get; set; }
        public string? ContrasenaZoom { get; set; }
        public string? NombreAuxiliar { get; set; }
        public string? CelularAuxiliar { get; set; }
        public Guid IdTurno { get; set; }
        public Guid IdDocente { get; set; }
        public Guid IdModulo { get; set; }
=======
        public string GrupoNombre { get; set; }
        public string Cupos { get; set; }
        public string CuentaZoom { get; set; }
        public string Contraseña { get; set; }
        public string? NombreAuxiliar { get; set; }
        public string? CelularAuxiliar { get; set; }
        public Guid IdModulo { get; set; }
        public Guid IdPersona { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public Guid IdModalidad { get; set; }
    }
}
