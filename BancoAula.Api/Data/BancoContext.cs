using BancoAula.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Data;

public class BancoContext(DbContextOptions<BancoContext> options) : DbContext(options)
{
    public DbSet<Agencia> Agencias => Set<Agencia>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();
    public DbSet<Cartao> Cartoes => Set<Cartao>();
    public DbSet<CompraCartao> ComprasCartao => Set<CompraCartao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Conta>().Property(x => x.Saldo).HasPrecision(12, 2);
        modelBuilder.Entity<Transacao>().Property(x => x.Valor).HasPrecision(12, 2);
        modelBuilder.Entity<Emprestimo>().Property(x => x.ValorSolicitado).HasPrecision(12, 2);
        modelBuilder.Entity<Emprestimo>().Property(x => x.ValorTotal).HasPrecision(12, 2);
        modelBuilder.Entity<Emprestimo>().Property(x => x.TaxaJurosMensal).HasPrecision(8, 4);
        modelBuilder.Entity<Parcela>().Property(x => x.Valor).HasPrecision(12, 2);
        modelBuilder.Entity<Cartao>().Property(x => x.Limite).HasPrecision(12, 2);
        modelBuilder.Entity<Cartao>().Property(x => x.LimiteDisponivel).HasPrecision(12, 2);
        modelBuilder.Entity<CompraCartao>().Property(x => x.Valor).HasPrecision(12, 2);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties().Where(p => p.ClrType.IsEnum))
            {
                property.SetProviderClrType(typeof(string));
                property.SetColumnType("nvarchar(40)");
            }
        }

        modelBuilder.Entity<Cliente>().HasIndex(x => x.Cpf).IsUnique();
        modelBuilder.Entity<Conta>().HasIndex(x => x.Numero).IsUnique();
        modelBuilder.Entity<Cartao>().HasIndex(x => x.NumeroHash).IsUnique();
        modelBuilder.Entity<Conta>().HasOne(x => x.Cliente).WithMany(x => x.Contas).HasForeignKey(x => x.ClienteId);
        modelBuilder.Entity<Conta>().HasOne(x => x.Agencia).WithMany(x => x.Contas).HasForeignKey(x => x.AgenciaId);
        modelBuilder.Entity<Transacao>().HasOne(x => x.Conta).WithMany(x => x.Transacoes).HasForeignKey(x => x.ContaId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Emprestimo>().HasOne(x => x.Conta).WithMany(x => x.Emprestimos).HasForeignKey(x => x.ContaId);
        modelBuilder.Entity<Parcela>().HasOne(x => x.Emprestimo).WithMany(x => x.Parcelas).HasForeignKey(x => x.EmprestimoId);
        modelBuilder.Entity<Cartao>().HasOne(x => x.Conta).WithMany(x => x.Cartoes).HasForeignKey(x => x.ContaId);
        modelBuilder.Entity<CompraCartao>().HasOne(x => x.Cartao).WithMany(x => x.Compras).HasForeignKey(x => x.CartaoId);
    }
}
