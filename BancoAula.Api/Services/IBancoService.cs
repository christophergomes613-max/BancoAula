using BancoAula.Api.DTOs;
using BancoAula.Api.Models;

namespace BancoAula.Api.Services;

public interface IBancoService
{
    Task<Conta> AbrirContaAsync(AbrirContaRequest request);
    Task<Conta> EncerrarContaAsync(int id);
    Task<Transacao> DepositarAsync(int contaId, decimal valor);
    Task<Transacao> SacarAsync(int contaId, decimal valor);
    Task TransferirAsync(TransferenciaRequest request);
    Task<List<Transacao>> ExtratoAsync(int contaId, DateTime? inicio, DateTime? fim);
}
