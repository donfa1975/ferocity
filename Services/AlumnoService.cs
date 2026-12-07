using Ferocity.Data;
using Ferocity.Models;
using Microsoft.EntityFrameworkCore;

namespace Ferocity.Services;

public class AlumnoService
{
    private readonly IDbContextFactory<FerocityDbContext> _contextFactory;

    public AlumnoService(IDbContextFactory<FerocityDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Talumno>> GetAlumnos()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Talumnos.ToListAsync();
    }

    public async Task<string> GetNextCodigo()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var ultimoAlumno = await context.Talumnos.OrderByDescending(a => a.Idalumno).FirstOrDefaultAsync();
        if (ultimoAlumno is null)
            return "ALU-001";

        var ultimoCodigo = ultimoAlumno.Codigo;
        var numero = ultimoAlumno.Idalumno + 1;
        return $"ALU-{numero:D3}";
    }
    public async Task<bool> AddAlumnoAsync(Talumno alumno)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.Talumnos.Add(alumno);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAlumnoAsync(Talumno alumno)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.Talumnos.Update(alumno);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<Talumno?> GetAlumnoByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Talumnos.FirstOrDefaultAsync(a => a.Idalumno == id);
    }

    public async Task<bool> DesactivaAlumnoAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var alumno = await context.Talumnos.FirstOrDefaultAsync(a => a.Idalumno == id);
        if (alumno is null)
            return false;

        alumno.Activo = 0;
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ActivaAlumnoAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var alumno = await context.Talumnos.FirstOrDefaultAsync(a => a.Idalumno == id);
        if (alumno is null)
            return false;

        alumno.Activo = 1;
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RegistraPagoAsync(int id)
    {
        var fechaPago = DateTime.Now;
        var alumno = await GetAlumnoByIdAsync(id);
        if (alumno is null || !alumno.Valorapagar.HasValue) return false;
        DateTime proximoPago;
        if (alumno.Tipo == "Mensual")
            proximoPago = fechaPago.AddMonths(1);
        else if (alumno.Tipo == "Diario")
            proximoPago = fechaPago.AddDays(1);
        else
            return false;

        int diapago =(int)proximoPago.DayOfWeek;
        if(diapago==0)//domingo
        {
            proximoPago = proximoPago.AddDays(1);
        }
        else if (diapago == 6)//sabado
        {
            proximoPago = proximoPago.AddDays(2);
        }

        return await RegistraPagoAsync(id, alumno.Valorapagar.Value, fechaPago, proximoPago);
    }

    public async Task<bool> RegistraPagoAsync(int id, decimal valor, DateTime fechaPago, DateTime proximoPago)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var alumno = await context.Talumnos.FirstOrDefaultAsync(a => a.Idalumno == id);
        if (alumno is null || valor <= 0) return false;
        alumno.Fechaultimopago = fechaPago;
        alumno.Proximopago = proximoPago;
        context.Tpagos.Add(new Tpago
        {
            Idalumno = alumno.Idalumno,
            Fecha = fechaPago,
            Valor = valor,
            Tipo = 1
        });
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RegistraBiometria(int id, Tbiometrium bio)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var alumnoExiste = await context.Talumnos.AnyAsync(a => a.Idalumno == id);
        if (!alumnoExiste)
            return false;

        bio.Idalumno = id;
        bio.Fecha = DateTime.Now;
        context.Tbiometria.Add(bio);
        await context.SaveChangesAsync();
        return true;
    }
    //vamos a devolver la ultima Biometria
    public async Task<Tbiometrium?> GetUltimaBiometria(int idalumno)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var ultima = await context.Tbiometria.Where(x => x.Idalumno == idalumno).OrderByDescending(x => x.Idbiometria).FirstOrDefaultAsync();
        return ultima;
    }
    public async Task<List<Tbiometrium>> GetListaBiometria(int idalumno)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        List<Tbiometrium> lista = await context.Tbiometria.Where(x => x.Idalumno == idalumno).OrderByDescending(x => x.Idbiometria).Take(5).ToListAsync();
        return lista.OrderBy(x=>x.Idbiometria ).ToList();
    }
}

