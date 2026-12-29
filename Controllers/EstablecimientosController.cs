using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiciosApi.Data;
using ServiciosApi.Models;

namespace ServiciosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstablecimientosController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Establecimiento>>> Get([FromQuery] string? buscar = null)
    {
        var query = db.Establecimientos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var term = buscar.Trim().ToLower();
            query = query.Where(e =>
                e.Nombre.ToLower().Contains(term) ||
                e.Nit.ToLower().Contains(term) ||
                e.Barrio.ToLower().Contains(term));
        }

        return Ok(await query.ToListAsync());
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Establecimiento>> Post([FromBody] CrearEstablecimientoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Nit))
            return BadRequest("Establecimiento y NIT son obligatorios.");

        var entity = new Establecimiento
        {
            Nombre = dto.Nombre.Trim(),
            Encargado = dto.Encargado.Trim(),
            Direccion = dto.Direccion.Trim(),
            Barrio = dto.Barrio.Trim(),
            Celular = dto.Celular.Trim(),
            Nit = dto.Nit.Trim(),
            VencimientoFumigacion = dto.VencimientoFumigacion,
            VencimientoTanque = dto.VencimientoTanque,
            VencimientoExtintor = dto.VencimientoExtintor,
            VencimientoKit = dto.VencimientoKit,
            PrecioFumigacion = dto.PrecioFumigacion,
            PrecioTanque = dto.PrecioTanque,
            PrecioExtintor = dto.PrecioExtintor,
            PrecioKit = dto.PrecioKit,
            Observaciones = dto.Observaciones.Trim()
        };

        db.Establecimientos.Add(entity);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
    }

    [HttpGet("resumen")]
    public async Task<ActionResult<object>> GetResumen()
    {
        var items = await db.Establecimientos.ToListAsync();
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var limitePronto = hoy.AddDays(30);

        object Contar(Func<Establecimiento, DateOnly?> selector)
        {
            var fechas = items.Select(selector).Where(f => f.HasValue).Select(f => f!.Value).ToList();
            return new
            {
                vencidos = fechas.Count(f => f < hoy),
                vencenPronto = fechas.Count(f => f >= hoy && f <= limitePronto),
                vigentes = fechas.Count(f => f > limitePronto)
            };
        }

        return Ok(new
        {
            fumigacion = Contar(x => x.VencimientoFumigacion),
            tanque = Contar(x => x.VencimientoTanque),
            extintor = Contar(x => x.VencimientoExtintor),
            kit = Contar(x => x.VencimientoKit)
        });
    }
}
