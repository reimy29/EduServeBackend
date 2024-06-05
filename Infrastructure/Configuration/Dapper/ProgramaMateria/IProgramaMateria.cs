using System.Data;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaMateria
{
    public interface IProgramaMateria
    {
        Task<int> RegisterProgramaMateria(DataTable data);
    }
}
