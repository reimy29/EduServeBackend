using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Grupo
{
    public class UpdateGrupo : IRequest<int>
    {
        public Guid IdGrupo { get; set; }
<<<<<<< HEAD
        public string Nombre { get; set; }
        public string Cupos { get; set; }
        public string? CuentaZoom { get; set; }
        public string? ContrasenaZoom { get; set; }
        public string? NombreAuxiliar { get; set; }
        public string? CelularAuxiliar { get; set; }
        public Guid? IdModulo { get; set; }
        public Guid? IdDocente { get; set; }
=======
        public string GrupoNombre { get; set; }
        public string Cupos { get; set; }
        public string CuentaZoom { get; set; }
        public string Contraseña { get; set; }
        public string? NombreAuxiliar { get; set; }
        public string? CelularAuxiliar { get; set; }
        public Guid? IdModulo { get; set; }
        public Guid? IdPersona { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public Guid? IdModalidad { get; set; }
    }
}
