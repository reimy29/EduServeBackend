namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class UsuarioDto
    {
        public string? id { get; set; }
        public string? Password { get; set; }
        public string? Username { get; set; }
        public string Token { get; set; }
        public Boolean? response { get; set; }
    }
}
