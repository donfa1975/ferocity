using Ferocity.Data;
using Ferocity.Models;
using Microsoft.EntityFrameworkCore;

namespace Ferocity.Services;

public class PagosService(IDbContextFactory<FerocityDbContext> contextFactory)
{
    public async Task<List<Tpago>> GetPagosAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Tpagos.Include(p => p.IdalumnoNavigation)
            .OrderByDescending(p => p.Fecha).ThenByDescending(p => p.Idtpago).ToListAsync();
    }
}
