namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class MateriaDTO
    {
        public Guid IdMateria { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public Guid? IdModulo { get; set; }
        public Guid? IdGrupo { get; set; }
    }
}
