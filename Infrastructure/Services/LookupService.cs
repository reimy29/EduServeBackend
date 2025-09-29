using EduServer_Plataform.Application.Interfaces;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Infrastructure.Services
{
    public class LookupService : ILookupService
    {
        private readonly eduserverContext _context;

        public LookupService(eduserverContext context)
        {
            _context = context;
        }

        public async Task<Guid> GetDepartamentoIdByNameAsync(string nombre, CancellationToken cancellationToken)
        {
            var dep = await _context.Departamento
                .FirstOrDefaultAsync(d => d.Nombre == nombre, cancellationToken);

            if (dep == null)
                throw new Exception($"Departamento '{nombre}' no existe en la BD");

            return dep.IdDepartamento;
        }
        public async Task<Guid?> GetProvinciaIdByNameAsync(string nombre, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(nombre))
                return null;

            var prov = await _context.Provincia
                .FirstOrDefaultAsync(p => p.Nombre == nombre, cancellationToken);

            if (prov == null)
                throw new Exception($"Provincia '{nombre}' no existe en la BD");

            return prov.IdProvincia;
        }
        /*public async Task<Guid> GetProvinciaIdByNameAsync(string nombre, CancellationToken cancellationToken)
        {
            var prov = await _context.Provincia
                .FirstOrDefaultAsync(p => p.Nombre == nombre, cancellationToken);

            if (prov == null)
                throw new Exception($"Provincia '{nombre}' no existe en la BD");

            return prov.IdProvincia;
        }*/

        public async Task<Guid> GetPaisIdByNameAsync(string nombre, CancellationToken cancellationToken)
        {
            var pais = await _context.Pais
                .FirstOrDefaultAsync(p => p.Nombre == nombre, cancellationToken);

            if (pais == null)
                throw new Exception($"País '{nombre}' no existe en la BD");

            return pais.IdPais;
        }

        public async Task<Guid> GetTipoAdmisionIdByNameAsync(string nombre, CancellationToken cancellationToken)
        {
            var tipo = await _context.TipoAdmision
                .FirstOrDefaultAsync(t => t.Nombre == nombre, cancellationToken);

            if (tipo == null)
                throw new Exception($"Tipo de admisión '{nombre}' no existe en la BD");

            return tipo.IdTipoAdmision;
        }
        public async Task<Guid> GetGrupoIdByNameAsync(string nombre, CancellationToken cancellationToken)
        {
            var grupo = await _context.Grupo
                .FirstOrDefaultAsync(g => g.Nombre == nombre, cancellationToken);

            if (grupo == null)
                throw new Exception($"Grupo '{nombre}' no existe en la BD");

            return grupo.IdGrupo;
        }
        public async Task<Guid> GetProgramaIdByNameAsync(string nombre, CancellationToken cancellationToken)
        {
            var programa = await _context.Programa
                .FirstOrDefaultAsync(p => p.Nombre == nombre, cancellationToken);

            if (programa == null)
                throw new Exception($"Programa '{nombre}' no existe en la BD");

            return programa.IdPrograma;
        }

        public async Task<Guid> GetIdiomaIdByNameAsync(string nombre, CancellationToken cancellationToken)
        {
            var idioma = await _context.Idioma
                .FirstOrDefaultAsync(i => i.Nombre == nombre, cancellationToken);

            if (idioma == null)
                throw new Exception($"Idioma '{nombre}' no existe en la BD");

            return idioma.IdIdioma;
        }

        /*public async Task<Guid> GetNivelIdByNameAsync(string nombre, CancellationToken cancellationToken)
        {
            var nivel = await _context.Nivel
                .FirstOrDefaultAsync(n => n.Nombre == nombre, cancellationToken);

            if (nivel == null)
                throw new Exception($"Nivel '{nombre}' no existe en la BD");

            return nivel.IdNivel;
        }*/

        public async Task<Guid> GetModuloIdByNameAsync(string nombre, CancellationToken cancellationToken)
        {
            var modulo = await _context.Modulo
                .FirstOrDefaultAsync(m => m.Nombre == nombre, cancellationToken);

            if (modulo == null)
                throw new Exception($"Módulo '{nombre}' no existe en la BD");

            return modulo.IdModulo;
        }
    }
}

