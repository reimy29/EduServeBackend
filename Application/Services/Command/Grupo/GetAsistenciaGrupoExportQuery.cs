using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Grupo
{
    public class GetAsistenciaGrupoExportQuery : IRequest<byte[]>
    {
        public Guid IdGrupo { get; set; }
    }
}
