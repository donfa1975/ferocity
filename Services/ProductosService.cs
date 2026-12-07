using Ferocity.Data;
using Ferocity.Models;
using Microsoft.EntityFrameworkCore;

namespace Ferocity.Services;

public class ProductosService(IDbContextFactory<FerocityDbContext> contextFactory)
{
    public async Task<List<Tproducto>> GetProductosAsync() { await using var db=await contextFactory.CreateDbContextAsync(); return await db.Tproductos.OrderBy(x=>x.NombreProducto).ToListAsync(); }
    public async Task<List<Tkardex>> GetKardexAsync() { await using var db=await contextFactory.CreateDbContextAsync(); return await db.Tkardices.Include(x=>x.IdproductoNavigation).OrderByDescending(x=>x.Fecha).ThenByDescending(x=>x.Idkardex).ToListAsync(); }
    public async Task CrearProductoAsync(Tproducto producto) { await using var db=await contextFactory.CreateDbContextAsync(); db.Tproductos.Add(producto); await db.SaveChangesAsync(); }
    public async Task RegistrarMovimientoAsync(int producto, int cantidad, decimal precio, string detalle, bool esVenta, DateTime fecha)
    {
        if(cantidad<=0) throw new ArgumentOutOfRangeException(nameof(cantidad),"La cantidad debe ser mayor que cero.");
        await using var db=await contextFactory.CreateDbContextAsync();
        if(!await db.Tproductos.AnyAsync(x=>x.Idproducto==producto)) throw new InvalidOperationException("No se encontró el producto.");
        db.Tkardices.Add(new Tkardex { Idproducto=producto, Cantidad=esVenta ? -cantidad : cantidad, Precio=precio, Detalle=detalle, Fecha=fecha, TipoKardex=esVenta ? 2 : 1 });
        await db.SaveChangesAsync();
    }
}
