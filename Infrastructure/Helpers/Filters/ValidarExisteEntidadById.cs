using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Helpers.Filters
{
    public class ValidarExisteEntidadById<TEntity> : IAsyncActionFilter where TEntity : class
    {
        private readonly eduserverContext _context;
        private readonly string _idNombre;

        public ValidarExisteEntidadById(eduserverContext context, string idPropertyName = "id")
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _idNombre = idPropertyName ?? throw new ArgumentNullException(nameof(idPropertyName));
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (context.ActionArguments.TryGetValue(_idNombre, out var idValue) && idValue is Guid id)
            {
                var tipoEntidad = _context.Model.FindEntityType(typeof(TEntity));
                var primaryKey = tipoEntidad.FindPrimaryKey().Properties.FirstOrDefault();

                if (primaryKey == null)
                {
                    throw new InvalidOperationException($"La entidad {typeof(TEntity).Name} no tiene una clave primaria definida.");
                }

                var entidad = await _context.Set<TEntity>()
                    .Where(e => EF.Property<Guid>(e, primaryKey.Name) == id && EF.Property<bool>(e, "Habilitado") == true)
                    .FirstOrDefaultAsync();

                if (entidad == null)
                {
                    context.Result = new NotFoundObjectResult(new { info = $"No se encontró {typeof(TEntity).Name} con id: {id}" });
                    return;
                }

                context.HttpContext.Items[typeof(TEntity).Name] = entidad;
            }

            await next();
        }
    }
}
