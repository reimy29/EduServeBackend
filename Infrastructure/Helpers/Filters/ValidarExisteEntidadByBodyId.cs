using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Helpers.Filters
{
    public class ValidarExisteEntidadByBodyId<TEntity> : IAsyncActionFilter where TEntity : class
    {
        private readonly eduserverContext _context;

        public ValidarExisteEntidadByBodyId(eduserverContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var tipoEntidad = typeof(TEntity);
            var idPropertyName = $"Id{tipoEntidad.Name}";

            if (context.ActionArguments.TryGetValue("data", out var request))
            {
                var requestType = request.GetType();
                var idProperty = requestType.GetProperty(idPropertyName);
                Console.WriteLine("id nam:",idProperty.Name, idProperty.PropertyType.Name);

                if (idProperty != null)
                {
                    var idValue = (Guid?)idProperty.GetValue(request);

                    if (idValue.HasValue && !await EntidadExiste<TEntity>(idValue.Value))
                    {
                        /*context.Result = new BadRequestObjectResult(new { message = $"El {typeof(TEntity).Name} con id: {idValue} no existe" });
                        return;*/
                        throw new HandlerException(HttpStatusCode.BadRequest, new { message = $"El {typeof(TEntity).Name} no existe" });
                    }
                }
            }

            await next();
        }

        private async Task<bool> EntidadExiste<T>(Guid id) where T : class
        {
            var tipoEntidad = _context.Model.FindEntityType(typeof(T));
            var primaryKey = tipoEntidad.FindPrimaryKey().Properties.FirstOrDefault();
            if (primaryKey == null)
            {
                throw new InvalidOperationException($"La entidad {typeof(T).Name} no tiene una clave primaria definida.");
            }

            return await _context.Set<T>()
                .Where(e => EF.Property<Guid>(e, primaryKey.Name) == id && EF.Property<bool>(e, "Habilitado") == true)
                .AnyAsync();
        }
    }
}
