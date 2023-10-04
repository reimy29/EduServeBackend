using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using System.Data;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa
{
    public interface IPrograma
    {
        Task<int> RegisterPrograma(DataTable data);
    }
}
