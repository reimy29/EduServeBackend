using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Registro
{
    public class UpdateRegistroCongelado : IRequest<bool>
    {
            public Guid IdRegistro { get; set; }
            public bool EstaCongelado { get; set; }
            public string? TipoCongelacion { get; set; } // Debe ser string para coincidir con el DTO
        
    }
}
