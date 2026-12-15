using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Models;
using BancoAula.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class ContasController(BancoContext db, IBancoService service) : ControllerBase
{
    [HttpGet] public Task<List<Conta>> Get() => db.Contas.AsNoTracking().ToListAsync();
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) => await db.Contas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id) is { } c ? Ok(c) : NotFound();
    [HttpPost] public async Task<IActionResult> Post(AbrirContaRequest r) { var c = await service.AbrirContaAsync(r); return CreatedAtAction(nameof(Get), new { id = c.Id }, c); }
    [HttpPost("{id:int}/encerrar")] public async Task<IActionResult> Encerrar(int id) => Ok(await service.EncerrarContaAsync(id));
    [HttpPost("{id:int}/depositos")] public async Task<IActionResult> Depositar(int id, ValorRequest r) => Ok(await service.DepositarAsync(id, r.Valor));
    [HttpPost("{id:int}/saques")] public async Task<IActionResult> Sacar(int id, ValorRequest r) => Ok(await service.SacarAsync(id, r.Valor));
    [HttpPost("transferencias")] public async Task<IActionResult> Transferir(TransferenciaRequest r) { await service.TransferirAsync(r); return Ok(new { mensagem = "Transferência realizada." }); }
    [HttpGet("{id:int}/extrato")] public async Task<IActionResult> Extrato(int id, [FromQuery] DateTime? inicio, [FromQuery] DateTime? fim) => Ok(await service.ExtratoAsync(id, inicio, fim));
}
