using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Grupo
{
    public class GetNotasGrupoExportQuery : IRequest<byte[]>
    {
        public Guid IdGrupo { get; set; }
        public GetNotasGrupoExportQuery(Guid idGrupo)
        {
            IdGrupo = idGrupo;
        }
    }
}
