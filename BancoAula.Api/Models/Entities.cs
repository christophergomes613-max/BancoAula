using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Models;

public class Agencia
{
    public int Id { get; set; }
    [Required, MaxLength(10)] public string Codigo { get; set; } = "";
    [Required, MaxLength(120)] public string Nome { get; set; } = "";
    [Required, MaxLength(200)] public string Endereco { get; set; } = "";
    public ICollection<Conta> Contas { get; set; } = new List<Conta>();
}

public class Cliente
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string Nome { get; set; } = "";
    [Required, MaxLength(14)] public string Cpf { get; set; } = "";
    [Required, MaxLength(150), EmailAddress] public string Email { get; set; } = "";
    [Required, MaxLength(20)] public string Telefone { get; set; } = "";
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public ICollection<Conta> Contas { get; set; } = new List<Conta>();
}

public class Conta
{
    public int Id { get; set; }
    [Required, MaxLength(20)] public string Numero { get; set; } = "";
    public TipoConta Tipo { get; set; }
    public StatusConta Status { get; set; } = StatusConta.Ativa;
    public decimal Saldo { get; set; }
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public int AgenciaId { get; set; }
    public Agencia? Agencia { get; set; }
    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
    public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
    public ICollection<Cartao> Cartoes { get; set; } = new List<Cartao>();
}

public class Transacao
{
    public int Id { get; set; }
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    [MaxLength(300)] public string? Descricao { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;
    public int ContaId { get; set; }
    public Conta? Conta { get; set; }
    public int? ContaDestinoId { get; set; }
}

public class Emprestimo
{
    public int Id { get; set; }
    public decimal ValorSolicitado { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal TaxaJurosMensal { get; set; } = 0.02m;
    public int QuantidadeParcelas { get; set; }
    public StatusEmprestimo Status { get; set; } = StatusEmprestimo.Aprovado;
    public DateTime DataContratacao { get; set; } = DateTime.UtcNow;
    public int ContaId { get; set; }
    public Conta? Conta { get; set; }
    public ICollection<Parcela> Parcelas { get; set; } = new List<Parcela>();
}

public class Parcela
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public decimal Valor { get; set; }
    public DateTime Vencimento { get; set; }
    public StatusParcela Status { get; set; } = StatusParcela.Pendente;
    public DateTime? PagaEm { get; set; }
    public int EmprestimoId { get; set; }
    public Emprestimo? Emprestimo { get; set; }
}

public class Cartao
{
    public int Id { get; set; }
    [Required, MaxLength(64)] public string NumeroHash { get; set; } = "";
    [Required, MaxLength(4)] public string UltimosQuatro { get; set; } = "";
    public decimal Limite { get; set; }
    public decimal LimiteDisponivel { get; set; }
    public StatusCartao Status { get; set; } = StatusCartao.Ativo;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public int ContaId { get; set; }
    public Conta? Conta { get; set; }
    public ICollection<CompraCartao> Compras { get; set; } = new List<CompraCartao>();
}

public class CompraCartao
{
    public int Id { get; set; }
    public decimal Valor { get; set; }
    [Required, MaxLength(160)] public string Estabelecimento { get; set; } = "";
    public DateTime Data { get; set; } = DateTime.UtcNow;
    public bool Paga { get; set; }
    public int CartaoId { get; set; }
    public Cartao? Cartao { get; set; }
}
