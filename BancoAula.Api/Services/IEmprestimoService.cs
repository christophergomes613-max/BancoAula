using BancoAula.Api.DTOs;
using BancoAula.Api.Models;

namespace BancoAula.Api.Services;

public interface IEmprestimoService
{
    Task<Emprestimo> SolicitarAsync(EmprestimoRequest request);
    Task<Parcela> PagarParcelaAsync(int parcelaId);
    Task<Emprestimo> QuitarAsync(int emprestimoId);
}
