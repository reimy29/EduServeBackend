using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Pago
{
    public class PagoRepository : IPago
    {
        private readonly IFactoryConnection _factoryConnection;

        public PagoRepository (IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }


        public async Task<Guid> RegisterPago(PagoDto data)
        {
            var storeProcedure = "proc_create_pago";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<Guid>(storeProcedure, new
                {
                    inscripcion = data.Inscripcion,
                    metodoPago = data.MetodoPago,
                    fechaPago = data.FechaPago,
                    monto = data.Monto
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo el pago", error = e });

            }
        }
    }
}
