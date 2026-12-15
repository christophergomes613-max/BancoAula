# BancoAula API — Sistema de Gestão Bancária

API REST acadêmica desenvolvida em C# com ASP.NET Core 8,
Entity Framework Core e SQL Server.

## Tecnologias
- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- Git e GitHub

## Estrutura
- Controllers: endpoints HTTP.
- Services: regras de negócio.
- Repositories: acesso genérico aos dados.
- DTOs: objetos de entrada e saída.
- Models: entidades e enumerações.
- Data: contexto e mapeamento do banco.
- Middlewares: tratamento global de erros.
- Migrations: histórico de alterações do banco.
- database: script SQL e instruções.

## Executar

É necessário ter .NET 8 e uma instância SQL Server acessível.

Na pasta do projeto:

```bash
cd BancoAula.Api
dotnet restore
dotnet build
```

Configure a conexão SQL Server em `appsettings.json` ou pela
variável de ambiente `ConnectionStrings__BancoAula`.

Para atualizar o banco, com o SQL Server disponível:

```bash
dotnet ef database update
```

Para iniciar a API em ambiente de desenvolvimento:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run
```

Abra `/swagger` no endereço informado pelo terminal.

## Principais rotas

| Recurso | Operações |
|---|---|
| Agências | GET, POST, PUT e DELETE |
| Clientes | GET, POST, PUT e DELETE |
| Contas | Consulta, abertura e encerramento |
| Operações bancárias | Depósito, saque e transferência |
| Extrato | Consulta por período |
| Empréstimos | Solicitação, pagamento de parcelas e quitação |
| Cartões | Emissão, compra, fatura e bloqueio |

## Regras de negócio

- Contas precisam estar ativas para operações financeiras.
- Saques e transferências verificam saldo.
- Transferências utilizam transação do banco.
- Empréstimos possuem limites de valor e quantidade de parcelas.
- Pagamento de parcelas respeita a sequência.
- Cartões exigem conta corrente ativa.
- O número completo do cartão não é retornado pela API.
- Exceções são tratadas por middleware com Problem Details.

## Banco de dados

A migration inicial foi criada em `BancoAula.Api/Migrations`.
O script SQL está em `database/BancoAula.sql`.

A aplicação do script e os testes de integração dependem de
uma instância SQL Server disponível.

## Observação

Projeto acadêmico. Não deve ser utilizado em produção sem
autenticação, autorização, testes automatizados e auditoria
de segurança.
