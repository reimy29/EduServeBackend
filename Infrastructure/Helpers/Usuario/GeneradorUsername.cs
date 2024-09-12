using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace EduServer_Plataform.Infrastructure.Helpers.Usuario
{
    public class GeneradorUsername
    {
        private readonly eduserverContext _context;

        public GeneradorUsername(eduserverContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateUniqueUsernameAsync(string baseName, IDbContextTransaction transaction)
        {          
            string transformedYear = GetAnioTransformado();
            int nextSequenceValue = await GetNextSequenceValueFromSqlServer(transaction);
            string username = $"{baseName}{transformedYear}{nextSequenceValue}";
            return username;
        }

        private async Task<int> GetNextSequenceValueFromSqlServer(IDbContextTransaction transaction)
        {
            try
            {
                var connection = transaction.GetDbTransaction().Connection;
                var command = connection.CreateCommand();
                command.Transaction = transaction.GetDbTransaction();
                command.CommandText = "SELECT NEXT VALUE FOR UserSecuenciaUnique;";
                var result = await command.ExecuteScalarAsync();

                if (result != null && int.TryParse(result.ToString(), out int nextValue))
                {
                    return nextValue;
                }
                else
                {
                    throw new Exception("Error al obtener el siguiente valor de la secuencia.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el próximo valor de la secuencia desde db.", ex);
            }
        }

        public string GetAnioTransformado()
        {
            int anioActual = DateTime.Now.Year;
            string anioString = anioActual.ToString();
            string nuevoAnioTransformado = anioString.Substring(0, 1) + anioString.Substring(2);
            return nuevoAnioTransformado;
        }
    }
}
