using BancoAula.Api.Models;

namespace BancoAula.Api.DTOs;

public record ContaResponse(int Id, string Numero, TipoConta Tipo, StatusConta Status, decimal Saldo, int ClienteId, int AgenciaId);
public record TransacaoResponse(int Id, TipoTransacao Tipo, decimal Valor, string? Descricao, DateTime Data, int ContaId);
public record CartaoResponse(int Id, string UltimosQuatro, decimal Limite, decimal LimiteDisponivel, StatusCartao Status, int ContaId);
