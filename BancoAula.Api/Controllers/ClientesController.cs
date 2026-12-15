using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class ClientesController(BancoContext db) : ControllerBase
{
    [HttpGet] public Task<List<Cliente>> Get() => db.Clientes.AsNoTracking().ToListAsync();
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) => await db.Clientes.FindAsync(id) is { } c ? Ok(c) : NotFound();
    [HttpPost] public async Task<IActionResult> Post(ClienteRequest r) { if (await db.Clientes.AnyAsync(x => x.Cpf == r.Cpf)) return Conflict("CPF já cadastrado."); var c = new Cliente { Nome = r.Nome, Cpf = r.Cpf, Email = r.Email, Telefone = r.Telefone }; db.Clientes.Add(c); await db.SaveChangesAsync(); return CreatedAtAction(nameof(Get), new { id = c.Id }, c); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id, ClienteRequest r) { var c = await db.Clientes.FindAsync(id); if (c is null) return NotFound(); c.Nome = r.Nome; c.Cpf = r.Cpf; c.Email = r.Email; c.Telefone = r.Telefone; await db.SaveChangesAsync(); return Ok(c); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { var c = await db.Clientes.FindAsync(id); if (c is null) return NotFound(); if (await db.Contas.AnyAsync(x => x.ClienteId == id)) return Conflict("Cliente possui contas vinculadas."); db.Remove(c); await db.SaveChangesAsync(); return NoContent(); }
}
