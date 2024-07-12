using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Provincia
{
    public class DeleteProvincia : IRequest<int>
    {
        public Guid IdProvincia { get; set; }
    }
}
