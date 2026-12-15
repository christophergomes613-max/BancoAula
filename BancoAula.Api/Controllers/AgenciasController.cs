using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgenciasController(BancoContext db) : ControllerBase
{
    [HttpGet]
    public Task<List<Agencia>> Get() =>
        db.Agencias.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var agencia = await db.Agencias.FindAsync(id);
        return agencia is null ? NotFound() : Ok(agencia);
    }

    [HttpPost]
    public async Task<IActionResult> Post(AgenciaRequest request)
    {
        var agencia = new Agencia
        {
            Codigo = request.Codigo,
            Nome = request.Nome,
            Endereco = request.Endereco
        };

        db.Agencias.Add(agencia);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = agencia.Id }, agencia);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, AgenciaRequest request)
    {
        var agencia = await db.Agencias.FindAsync(id);
        if (agencia is null) return NotFound();

        agencia.Codigo = request.Codigo;
        agencia.Nome = request.Nome;
        agencia.Endereco = request.Endereco;

        await db.SaveChangesAsync();
        return Ok(agencia);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var agencia = await db.Agencias.FindAsync(id);
        if (agencia is null) return NotFound();

        if (await db.Contas.AnyAsync(x => x.AgenciaId == id))
            return Conflict("Agência possui contas vinculadas.");

        db.Agencias.Remove(agencia);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
