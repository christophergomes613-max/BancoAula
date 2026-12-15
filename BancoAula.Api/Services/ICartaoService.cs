using BancoAula.Api.DTOs;
using BancoAula.Api.Models;

namespace BancoAula.Api.Services;

public interface ICartaoService
{
    Task<Cartao> EmitirAsync(CartaoRequest request);
    Task<CompraCartao> ComprarAsync(int cartaoId, CompraRequest request);
    Task<List<CompraCartao>> FaturaAsync(int cartaoId, int mes, int ano);
    Task<Cartao> AlterarStatusAsync(int cartaoId, bool bloquear);
    Task PagarFaturaAsync(int cartaoId, int contaId, int mes, int ano);
}
