using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Models;
using BancoAula.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class EmprestimosController(BancoContext db, IEmprestimoService service) : ControllerBase
{
    [HttpGet] public Task<List<Emprestimo>> Get() => db.Emprestimos.Include(x => x.Parcelas).AsNoTracking().ToListAsync();
    [HttpPost] public async Task<IActionResult> Solicitar(EmprestimoRequest r) => Ok(await service.SolicitarAsync(r));
    [HttpPost("parcelas/{parcelaId:int}/pagar")] public async Task<IActionResult> PagarParcela(int parcelaId) => Ok(await service.PagarParcelaAsync(parcelaId));
    [HttpPost("{id:int}/quitar")] public async Task<IActionResult> Quitar(int id) => Ok(await service.QuitarAsync(id));
}
