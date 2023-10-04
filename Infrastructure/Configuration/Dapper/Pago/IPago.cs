using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Pago
{
    public interface IPago
    {
        Task<Guid> RegisterPago(PagoDto data);
    }
}
