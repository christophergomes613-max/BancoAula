using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmprestimosController(
    BancoContext db,
    IEmprestimoService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var dados = await db.Emprestimos
            .Include(x => x.Parcelas)
            .AsNoTracking()
            .ToListAsync();

        return Ok(dados);
    }

    [HttpPost]
    public async Task<IActionResult> Solicitar(EmprestimoRequest request)
    {
        var emprestimo = await service.SolicitarAsync(request);
        return Ok(emprestimo);
    }

    [HttpPost("parcelas/{parcelaId:int}/pagar")]
    public async Task<IActionResult> PagarParcela(int parcelaId)
    {
        var parcela = await service.PagarParcelaAsync(parcelaId);
        return Ok(parcela);
    }

    [HttpPost("{id:int}/quitar")]
    public async Task<IActionResult> Quitar(int id)
    {
        var emprestimo = await service.QuitarAsync(id);
        return Ok(emprestimo);
    }
}
