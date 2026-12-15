using System.Security.Cryptography;
using System.Text;
using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Services;

public class CartaoService(BancoContext db) : ICartaoService
{
    public async Task<Cartao> EmitirAsync(CartaoRequest r)
    {
        if (r.Limite < 500 || r.Limite > 20000) throw new RegraNegocioException("O limite deve estar entre R$ 500 e R$ 20.000.");
        var conta = await db.Contas.FindAsync(r.ContaId) ?? throw new RegraNegocioException("Conta não encontrada.");
        if (conta.Tipo != TipoConta.Corrente || conta.Status != StatusConta.Ativa) throw new RegraNegocioException("Cartão exige conta corrente ativa.");
        var numero = string.Concat(Enumerable.Range(0, 16).Select(_ => RandomNumberGenerator.GetInt32(0, 10).ToString()));
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(numero)));
        var card = new Cartao { NumeroHash = hash, UltimosQuatro = numero[^4..], Limite = r.Limite, LimiteDisponivel = r.Limite, ContaId = r.ContaId };
        db.Cartoes.Add(card); await db.SaveChangesAsync(); return card;
    }

    public async Task<CompraCartao> ComprarAsync(int cartaoId, CompraRequest r)
    {
        if (r.Valor <= 0) throw new RegraNegocioException("O valor da compra deve ser positivo.");
        var c = await db.Cartoes.FindAsync(cartaoId) ?? throw new RegraNegocioException("Cartão não encontrado.");
        if (c.Status != StatusCartao.Ativo) throw new RegraNegocioException("Cartão bloqueado ou cancelado.");
        if (c.LimiteDisponivel < r.Valor) throw new RegraNegocioException("Limite insuficiente.");
        c.LimiteDisponivel -= r.Valor;
        var compra = new CompraCartao { CartaoId = c.Id, Valor = r.Valor, Estabelecimento = r.Estabelecimento };
        db.ComprasCartao.Add(compra); await db.SaveChangesAsync(); return compra;
    }

    public Task<List<CompraCartao>> FaturaAsync(int cartaoId, int mes, int ano)
    {
        if (mes is < 1 or > 12 || ano < 2000) throw new RegraNegocioException("Mês ou ano inválido.");
        return db.ComprasCartao.AsNoTracking()
            .Where(x => x.CartaoId == cartaoId && x.Data.Month == mes && x.Data.Year == ano)
            .OrderBy(x => x.Data).ToListAsync();
    }

    public async Task<Cartao> AlterarStatusAsync(int cartaoId, bool bloquear)
    {
        var c = await db.Cartoes.FindAsync(cartaoId) ?? throw new RegraNegocioException("Cartão não encontrado.");
        if (c.Status == StatusCartao.Cancelado) throw new RegraNegocioException("Cartão cancelado não pode ser alterado.");
        c.Status = bloquear ? StatusCartao.Bloqueado : StatusCartao.Ativo;
        await db.SaveChangesAsync(); return c;
    }

    public async Task PagarFaturaAsync(int cartaoId, int contaId, int mes, int ano)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var card = await db.Cartoes.FindAsync(cartaoId) ?? throw new RegraNegocioException("Cartão não encontrado.");
        var conta = await db.Contas.FindAsync(contaId) ?? throw new RegraNegocioException("Conta para pagamento não encontrada.");
        if (card.ContaId != contaId) throw new RegraNegocioException("A conta informada não pertence ao cartão.");
        if (mes is < 1 or > 12 || ano < 2000) throw new RegraNegocioException("Mês ou ano inválido.");
        var compras = await db.ComprasCartao.Where(x => x.CartaoId == cartaoId && x.Data.Month == mes && x.Data.Year == ano).ToListAsync();
        var comprasPendentes = compras.Where(x => !x.Paga).ToList();
        var total = comprasPendentes.Sum(x => x.Valor);
        if (total <= 0) throw new RegraNegocioException("Não há compras pendentes para essa fatura.");
        if (conta.Saldo < total) throw new RegraNegocioException("Saldo insuficiente para pagar a fatura.");
        conta.Saldo -= total; card.LimiteDisponivel = Math.Min(card.Limite, card.LimiteDisponivel + total);
        db.Transacoes.Add(new Transacao { ContaId = conta.Id, Tipo = TipoTransacao.PagamentoFatura, Valor = total, Descricao = $"Pagamento da fatura {mes}/{ano}" });
        foreach (var compra in comprasPendentes) compra.Paga = true;
        await db.SaveChangesAsync(); await tx.CommitAsync();
    }
}
