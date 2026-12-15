
using BancoAula.Api.Data;
using BancoAula.Api.DTOs;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Services;

public class BancoService(BancoContext db) : IBancoService
{
    private static void ValidarValor(decimal valor)
    {
        if (valor <= 0)
            throw new RegraNegocioException("O valor deve ser maior que zero.");
    }

    public async Task<Conta> AbrirContaAsync(AbrirContaRequest r)
    {
        if (!await db.Clientes.AnyAsync(x => x.Id == r.ClienteId))
            throw new RegraNegocioException("Cliente não encontrado.");

        if (!await db.Agencias.AnyAsync(x => x.Id == r.AgenciaId))
            throw new RegraNegocioException("Agência não encontrada.");

        if (await db.Contas.AnyAsync(x => x.Numero == r.Numero))
            throw new RegraNegocioException("Número de conta já cadastrado.");

        var conta = new Conta
        {
            Numero = r.Numero,
            Tipo = r.Tipo,
            ClienteId = r.ClienteId,
            AgenciaId = r.AgenciaId,
            Saldo = 0
        };

        db.Contas.Add(conta);
        await db.SaveChangesAsync();

        return conta;
    }

    public async Task<Conta> EncerrarContaAsync(int id)
    {
        var conta = await db.Contas.FindAsync(id)
            ?? throw new RegraNegocioException("Conta não encontrada.");

        if (conta.Saldo != 0)
            throw new RegraNegocioException(
                "A conta precisa estar com saldo zero para ser encerrada.");

        if (await db.Emprestimos.AnyAsync(x =>
            x.ContaId == id &&
            x.Status == StatusEmprestimo.Aprovado))
            throw new RegraNegocioException("Existem empréstimos ativos.");

        if (await db.Parcelas.AnyAsync(x =>
            x.Emprestimo!.ContaId == id &&
            x.Status == StatusParcela.Pendente))
            throw new RegraNegocioException("Existem parcelas pendentes.");

        conta.Status = StatusConta.Encerrada;

        await db.SaveChangesAsync();

        return conta;
    }

    public async Task<Transacao> DepositarAsync(int contaId, decimal valor)
    {
        ValidarValor(valor);

        var conta = await db.Contas.FindAsync(contaId)
            ?? throw new RegraNegocioException("Conta não encontrada.");

        if (conta.Status != StatusConta.Ativa)
            throw new RegraNegocioException("Conta não está ativa.");

        conta.Saldo += valor;

        var transacao = new Transacao
        {
            ContaId = contaId,
            Tipo = TipoTransacao.Deposito,
            Valor = valor,
            Descricao = "Depósito"
        };

        db.Transacoes.Add(transacao);
        await db.SaveChangesAsync();

        return transacao;
    }

    public async Task<Transacao> SacarAsync(int contaId, decimal valor)
    {
        ValidarValor(valor);

        var conta = await db.Contas.FindAsync(contaId)
            ?? throw new RegraNegocioException("Conta não encontrada.");

        if (conta.Status != StatusConta.Ativa)
            throw new RegraNegocioException("Conta não está ativa.");

        if (conta.Saldo < valor)
            throw new RegraNegocioException("Saldo insuficiente.");

        conta.Saldo -= valor;

        var transacao = new Transacao
        {
            ContaId = contaId,
            Tipo = TipoTransacao.Saque,
            Valor = valor,
            Descricao = "Saque"
        };

        db.Transacoes.Add(transacao);
        await db.SaveChangesAsync();

        return transacao;
    }

    public async Task TransferirAsync(TransferenciaRequest r)
    {
        ValidarValor(r.Valor);

        if (r.ContaOrigemId == r.ContaDestinoId)
            throw new RegraNegocioException("As contas devem ser diferentes.");

        await using var tx = await db.Database.BeginTransactionAsync();

        try
        {
            var origem = await db.Contas.SingleOrDefaultAsync(
                x => x.Id == r.ContaOrigemId);

            var destino = await db.Contas.SingleOrDefaultAsync(
                x => x.Id == r.ContaDestinoId);

            if (origem is null || destino is null)
                throw new RegraNegocioException(
                    "Conta de origem ou destino não encontrada.");

            if (origem.Status != StatusConta.Ativa ||
                destino.Status != StatusConta.Ativa)
                throw new RegraNegocioException(
                    "As duas contas precisam estar ativas.");

            if (origem.Saldo < r.Valor)
                throw new RegraNegocioException("Saldo insuficiente.");

            origem.Saldo -= r.Valor;
            destino.Saldo += r.Valor;

            db.Transacoes.AddRange(
                new Transacao
                {
                    ContaId = origem.Id,
                    ContaDestinoId = destino.Id,
                    Tipo = TipoTransacao.TransferenciaEnviada,
                    Valor = r.Valor,
                    Descricao = $"Transferência para conta {destino.Numero}"
                },
                new Transacao
                {
                    ContaId = destino.Id,
                    ContaDestinoId = origem.Id,
                    Tipo = TipoTransacao.TransferenciaRecebida,
                    Valor = r.Valor,
                    Descricao = $"Transferência da conta {origem.Numero}"
                });

            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<List<Transacao>> ExtratoAsync(
        int contaId, DateTime? inicio, DateTime? fim)
    {
        if (!await db.Contas.AnyAsync(x => x.Id == contaId))
            throw new RegraNegocioException("Conta não encontrada.");

        if (inicio.HasValue && fim.HasValue &&
            inicio.Value > fim.Value)
            throw new RegraNegocioException(
                "A data inicial não pode ser posterior à data final.");

        var query = db.Transacoes
            .AsNoTracking()
            .Where(x => x.ContaId == contaId);

        if (inicio.HasValue)
            query = query.Where(x => x.Data >= inicio.Value);

        if (fim.HasValue)
            query = query.Where(x => x.Data <= fim.Value);

        return await query
            .OrderByDescending(x => x.Data)
            .ToListAsync();
    }
}

