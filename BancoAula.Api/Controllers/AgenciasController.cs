using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class AgenciasController(BancoContext db) : ControllerBase
{
    [HttpGet] public Task<List<Agencia>> Get() => db.Agencias.AsNoTracking().ToListAsync();
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) => await db.Agencias.FindAsync(id) is { } a ? Ok(a) : NotFound();
    [HttpPost] public async Task<IActionResult> Post(AgenciaRequest r) { var a = new Agencia { Codigo = r.Codigo, Nome = r.Nome, Endereco = r.Endereco }; db.Agencias.Add(a); await db.SaveChangesAsync(); return CreatedAtAction(nameof(Get), new { id = a.Id }, a); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id, AgenciaRequest r) { var a = await db.Agencias.FindAsync(id); if (a is null) return NotFound(); a.Codigo = r.Codigo; a.Nome = r.Nome; a.Endereco = r.Endereco; await db.SaveChangesAsync(); return Ok(a); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { var a = await db.Agencias.FindAsync(id); if (a is null) return NotFound(); db.Remove(a); await db.SaveChangesAsync(); return NoContent(); }
}
