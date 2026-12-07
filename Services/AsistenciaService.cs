using Ferocity.Data;
using Ferocity.Models;
using Microsoft.EntityFrameworkCore;

namespace Ferocity.Services;

public class AsistenciaService(IDbContextFactory<FerocityDbContext> contextFactory)
{
    public async Task<List<Tasistencia>> GetAsistenciasAsync(string? codigo=null)
    {
        await using var db=await contextFactory.CreateDbContextAsync();
        var query=db.Tasistencias.AsQueryable();
        if(!string.IsNullOrWhiteSpace(codigo)) query=query.Where(x=>x.CodigoAlumno==codigo);
        return await query.OrderByDescending(x=>x.Fecha).ThenByDescending(x=>x.Idasistencia).ToListAsync();
    }
    public async Task<List<Talumno>> GetAlumnosAsync() { await using var db=await contextFactory.CreateDbContextAsync(); return await db.Talumnos.OrderBy(x=>x.Apellidos).ThenBy(x=>x.Nombres).ToListAsync(); }
}
