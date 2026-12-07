using Ferocity.Data;
using Ferocity.Models;
using Microsoft.EntityFrameworkCore;

namespace Ferocity.Services;

public class GastosService(IDbContextFactory<FerocityDbContext> contextFactory)
{
    public async Task<List<Ttipogasto>> GetTiposAsync() { await using var db=await contextFactory.CreateDbContextAsync(); return await db.Ttipogastos.OrderBy(x=>x.Gasto).ToListAsync(); }
    public async Task<List<Tgasto>> GetGastosAsync() { await using var db=await contextFactory.CreateDbContextAsync(); return await db.Tgastos.Include(x=>x.IdtipogastoNavigation).OrderByDescending(x=>x.Fecha).ThenByDescending(x=>x.Igasto).ToListAsync(); }
    public async Task CrearTipoAsync(string nombre) { await using var db=await contextFactory.CreateDbContextAsync(); db.Ttipogastos.Add(new Ttipogasto { Gasto=nombre.Trim() }); await db.SaveChangesAsync(); }
    public async Task RegistrarGastoAsync(int tipo, decimal valor, DateTime fecha) { if(valor<=0) throw new ArgumentOutOfRangeException(nameof(valor),"El valor debe ser mayor que cero."); await using var db=await contextFactory.CreateDbContextAsync(); db.Tgastos.Add(new Tgasto { Idtipogasto=tipo, Valor=valor, Fecha=fecha }); await db.SaveChangesAsync(); }
}
