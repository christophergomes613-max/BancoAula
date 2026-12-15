using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Services;

public class EmprestimoService(BancoContext db) : IEmprestimoService
{
    public async Task<Emprestimo> SolicitarAsync(EmprestimoRequest r)
    {
        if (r.Valor < 500 || r.Valor > 50000) throw new RegraNegocioException("O empréstimo deve ser entre R$ 500 e R$ 50.000.");
        if (r.QuantidadeParcelas < 6 || r.QuantidadeParcelas > 48) throw new RegraNegocioException("A quantidade deve ser entre 6 e 48 parcelas.");
        var conta = await db.Contas.Include(x => x.Emprestimos).SingleOrDefaultAsync(x => x.Id == r.ContaId)
            ?? throw new RegraNegocioException("Conta não encontrada.");
        if (conta.Status != StatusConta.Ativa || conta.Tipo != TipoConta.Corrente) throw new RegraNegocioException("É necessário possuir conta corrente ativa.");
        if (conta.Saldo < r.Valor * 0.10m) throw new RegraNegocioException("Saldo insuficiente para aprovação: é necessário saldo de pelo menos 10% do valor solicitado.");
        var taxa = 0.02m;
        var i = (double)taxa; var n = r.QuantidadeParcelas;
        var parcela = (decimal)((double)r.Valor * i / (1 - Math.Pow(1 + i, -n)));
        var total = decimal.Round(parcela * n, 2);
        var emprestimo = new Emprestimo { ContaId = conta.Id, ValorSolicitado = r.Valor, ValorTotal = total, QuantidadeParcelas = n, TaxaJurosMensal = taxa };
        for (var p = 1; p <= n; p++)
            emprestimo.Parcelas.Add(new Parcela { Numero = p, Valor = decimal.Round(parcela, 2), Vencimento = DateTime.UtcNow.Date.AddMonths(p) });
        await using var tx = await db.Database.BeginTransactionAsync();
        conta.Saldo += r.Valor;
        db.Transacoes.Add(new Transacao { ContaId = conta.Id, Tipo = TipoTransacao.CreditoEmprestimo, Valor = r.Valor, Descricao = "Crédito de empréstimo" });
        db.Emprestimos.Add(emprestimo);
        await db.SaveChangesAsync(); await tx.CommitAsync();
        return emprestimo;
    }

    public async Task<Parcela> PagarParcelaAsync(int parcelaId)
    {
        var parcela = await db.Parcelas.Include(x => x.Emprestimo)!.ThenInclude(x => x!.Conta)
            .SingleOrDefaultAsync(x => x.Id == parcelaId) ?? throw new RegraNegocioException("Parcela não encontrada.");
        if (parcela.Status == StatusParcela.Paga) throw new RegraNegocioException("Parcela já paga.");
        var anterior = await db.Parcelas.AnyAsync(x => x.EmprestimoId == parcela.EmprestimoId && x.Numero < parcela.Numero && x.Status == StatusParcela.Pendente);
        if (anterior) throw new RegraNegocioException("Pague as parcelas em ordem.");
        var conta = parcela.Emprestimo!.Conta!;
        if (conta.Saldo < parcela.Valor) throw new RegraNegocioException("Saldo insuficiente.");
        conta.Saldo -= parcela.Valor; parcela.Status = StatusParcela.Paga; parcela.PagaEm = DateTime.UtcNow;
        db.Transacoes.Add(new Transacao { ContaId = conta.Id, Tipo = TipoTransacao.PagamentoParcela, Valor = parcela.Valor, Descricao = $"Pagamento da parcela {parcela.Numero}" });
        if (!await db.Parcelas.AnyAsync(x => x.EmprestimoId == parcela.EmprestimoId && x.Status == StatusParcela.Pendente))
            parcela.Emprestimo.Status = StatusEmprestimo.Quitado;
        await db.SaveChangesAsync(); return parcela;
    }

    public async Task<Emprestimo> QuitarAsync(int emprestimoId)
    {
        var e = await db.Emprestimos.Include(x => x.Parcelas).Include(x => x.Conta).SingleOrDefaultAsync(x => x.Id == emprestimoId)
            ?? throw new RegraNegocioException("Empréstimo não encontrado.");
        var pendentes = e.Parcelas.Where(x => x.Status == StatusParcela.Pendente).ToList();
        var total = pendentes.Sum(x => x.Valor);
        if (e.Conta!.Saldo < total) throw new RegraNegocioException("Saldo insuficiente para quitação.");
        e.Conta.Saldo -= total;
        foreach (var p in pendentes) { p.Status = StatusParcela.Paga; p.PagaEm = DateTime.UtcNow; }
        e.Status = StatusEmprestimo.Quitado;
        db.Transacoes.Add(new Transacao { ContaId = e.ContaId, Tipo = TipoTransacao.PagamentoParcela, Valor = total, Descricao = "Quitação antecipada do empréstimo" });
        await db.SaveChangesAsync(); return e;
    }
}
