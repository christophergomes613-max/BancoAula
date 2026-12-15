using BancoAula.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.DTOs;

public record AgenciaRequest([Required, MaxLength(10)] string Codigo, [Required, MaxLength(120)] string Nome, [Required, MaxLength(200)] string Endereco);
public record ClienteRequest([Required, MaxLength(120)] string Nome, [Required, MaxLength(14)] string Cpf, [Required, EmailAddress] string Email, [Required] string Telefone);
public record AbrirContaRequest(int ClienteId, int AgenciaId, TipoConta Tipo, string Numero);
public record ValorRequest(decimal Valor);
public record TransferenciaRequest(int ContaOrigemId, int ContaDestinoId, decimal Valor);
public record EmprestimoRequest(int ContaId, decimal Valor, int QuantidadeParcelas);
public record CartaoRequest(int ContaId, decimal Limite);
public record CompraRequest(decimal Valor, string Estabelecimento);
public record PagamentoParcelaRequest(int ParcelaId);
public record PagarFaturaRequest(int ContaId, int Mes, int Ano);
