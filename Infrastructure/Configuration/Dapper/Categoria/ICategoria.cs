using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Categoria
{
    public interface ICategoria
    {
        Task<int> Register(CategoriaDTO param);
    }
}
