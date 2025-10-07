using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Grupo
{
    public class GetGrupoUserNameExportADM : IRequest<byte[]>
    {
        public Guid IdGrupo { get; set; }
        public GetGrupoUserNameExportADM(Guid idGrupo)
        {
            IdGrupo = idGrupo;
        }
    }
}
