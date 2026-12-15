using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class CartoesController(BancoContext db, ICartaoService service) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get() => Ok(await db.Cartoes.AsNoTracking().Select(x => new { x.Id, x.UltimosQuatro, x.Limite, x.LimiteDisponivel, x.Status, x.ContaId }).ToListAsync());
    [HttpPost] public async Task<IActionResult> Emitir(CartaoRequest r) { var c = await service.EmitirAsync(r); return Ok(new { c.Id, c.UltimosQuatro, c.Limite, c.LimiteDisponivel, c.Status, c.ContaId }); }
    [HttpPost("{id:int}/compras")] public async Task<IActionResult> Comprar(int id, CompraRequest r) => Ok(await service.ComprarAsync(id, r));
    [HttpGet("{id:int}/fatura")] public async Task<IActionResult> Fatura(int id, [FromQuery] int mes, [FromQuery] int ano) => Ok(await service.FaturaAsync(id, mes, ano));
    [HttpPost("{id:int}/bloquear")] public async Task<IActionResult> Bloquear(int id) { var c = await service.AlterarStatusAsync(id, true); return Ok(new { c.Id, c.UltimosQuatro, c.Status }); }
    [HttpPost("{id:int}/desbloquear")] public async Task<IActionResult> Desbloquear(int id) { var c = await service.AlterarStatusAsync(id, false); return Ok(new { c.Id, c.UltimosQuatro, c.Status }); }
    [HttpPost("{id:int}/pagar-fatura")] public async Task<IActionResult> PagarFatura(int id, PagarFaturaRequest r) { await service.PagarFaturaAsync(id, r.ContaId, r.Mes, r.Ano); return Ok(new { mensagem = "Fatura paga." }); }
}
