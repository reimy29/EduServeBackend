namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class ActividadDTO
    {
        public Guid IdActividad { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Nota { get; set; }
        public float Ponderacion { get; set; }
    }
}
