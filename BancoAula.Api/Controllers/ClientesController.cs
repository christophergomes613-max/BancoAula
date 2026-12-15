using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController(BancoContext db) : ControllerBase
{
    [HttpGet]
    public Task<List<Cliente>> Get() =>
        db.Clientes.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var cliente = await db.Clientes.FindAsync(id);
        return cliente is null ? NotFound() : Ok(cliente);
    }

    [HttpPost]
    public async Task<IActionResult> Post(ClienteRequest request)
    {
        if (await db.Clientes.AnyAsync(x => x.Cpf == request.Cpf))
            return Conflict("CPF já cadastrado.");

        var cliente = new Cliente
        {
            Nome = request.Nome,
            Cpf = request.Cpf,
            Email = request.Email,
            Telefone = request.Telefone
        };

        db.Clientes.Add(cliente);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = cliente.Id }, cliente);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, ClienteRequest request)
    {
        var cliente = await db.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();

        var cpfDuplicado = await db.Clientes.AnyAsync(
            x => x.Cpf == request.Cpf && x.Id != id);

        if (cpfDuplicado)
            return Conflict("Esse CPF já pertence a outro cliente.");

        cliente.Nome = request.Nome;
        cliente.Cpf = request.Cpf;
        cliente.Email = request.Email;
        cliente.Telefone = request.Telefone;

        await db.SaveChangesAsync();
        return Ok(cliente);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await db.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();

        if (await db.Contas.AnyAsync(x => x.ClienteId == id))
            return Conflict("Cliente possui contas vinculadas.");

        db.Clientes.Remove(cliente);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
