namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class NotificacionDTO
    {
        public Guid Id { get; set; }
        public string Mensaje { get; set; }
        public Guid? IdUsuarioDestino { get; set; }
        public string RolDestino { get; set; }
        public bool Leido { get; set; }
        public DateTime Fecha { get; set; }
        public Guid? IdEstudiante { get; set; }
    }
}
