namespace BancoAula.Api.Models;

public enum TipoConta { Corrente, Poupanca, Salario }
public enum StatusConta { Ativa, Encerrada, Bloqueada }
public enum TipoTransacao { Deposito, Saque, TransferenciaEnviada, TransferenciaRecebida, CreditoEmprestimo, PagamentoParcela, PagamentoFatura }
public enum StatusEmprestimo { Aprovado, Quitado, Reprovado }
public enum StatusParcela { Pendente, Paga }
public enum StatusCartao { Ativo, Bloqueado, Cancelado }
