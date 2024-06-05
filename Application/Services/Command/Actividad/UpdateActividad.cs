using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Actividad
{
    public class UpdateActividad : IRequest<int>
    {
        public Guid IdActividad { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int? Nota { get; set; }
        public float? Ponderacion { get; set; }
    }
}
