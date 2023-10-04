using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Programa
{
    public class UpdatePrograma : IRequest<int>
    {
        public Guid IdPrograma { get; set; }
        public Guid? IdCategoria { get; set; }
        public Guid? IdMateria { get; set; }
        public string? Nombre { get; set; }
        public int? Duracion { get; set; }
    }
}
