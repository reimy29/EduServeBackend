namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class UsuarioDto
    {
        public string? Id { get; set; }
        public string? Password { get; set; }
        public string? Username { get; set; }
        public string Token { get; set; }
        public string? NombreCompleto { get; set; }
        public string? CodEstudiante { get;set; }
        public Boolean? Response { get; set; }
        public DateTime EndDate { get; set; }
    }
}
