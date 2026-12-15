# BancoAula API — Sistema de Gestão Bancária

API REST desenvolvida em C# / ASP.NET Core 8, com Entity Framework Core e SQL Server.

## Requisitos
- .NET 8 SDK
- Docker e Docker Compose (para executar SQL Server localmente), ou uma instância SQL Server acessível
- Git

## Executar no Steam Deck (SteamOS / Linux)
Abra o terminal na pasta do projeto:

```bash
docker compose up -d
cd BancoAula.Api
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Acesse o endereço HTTPS/HTTP informado pelo terminal e acrescente `/swagger`.

> Se o Docker não estiver instalado ou habilitado no Steam Deck, configure uma instância SQL Server acessível e ajuste `ConnectionStrings:BancoAula` em `appsettings.json`.

## Organização
- `Controllers`: endpoints HTTP.
- `Services`: regras de negócio e operações bancárias.
- `Repositories`: abstração genérica de acesso a dados.
- `DTOs`: contratos de entrada e saída.
- `Models`: entidades e enums.
- `Data`: DbContext e mapeamento EF Core.
- `Middlewares`: tratamento global de exceções com Problem Details.
- `database`: instruções para gerar o script SQL pelas migrations.

## Principais rotas
| Recurso | Rotas |
|---|---|
| Agências | `GET/POST/PUT/DELETE /api/agencias` |
| Clientes | `GET/POST/PUT/DELETE /api/clientes` |
| Contas | `GET/POST /api/contas`, `POST /api/contas/{id}/encerrar` |
| Operações | `POST /api/contas/{id}/depositos`, `POST /api/contas/{id}/saques`, `POST /api/contas/transferencias` |
| Extrato | `GET /api/contas/{id}/extrato?inicio=...&fim=...` |
| Empréstimos | `POST /api/emprestimos`, `POST /api/emprestimos/parcelas/{id}/pagar`, `POST /api/emprestimos/{id}/quitar` |
| Cartões | `POST /api/cartoes`, `POST /api/cartoes/{id}/compras`, `GET /api/cartoes/{id}/fatura?mes=12&ano=2026` |
| Bloqueio | `POST /api/cartoes/{id}/bloquear`, `POST /api/cartoes/{id}/desbloquear` |

## Regras implementadas no serviço
- Conta precisa estar ativa para operações financeiras.
- Saque e transferência validam saldo.
- Transferência usa transação do banco para manter débito e crédito atômicos.
- Empréstimo entre R$ 500 e R$ 50.000, de 6 a 48 parcelas, com validação de saldo mínimo de 10% e taxa mensal de 2%.
- Pagamento de parcelas exige sequência.
- Cartão exige conta corrente ativa e limite entre R$ 500 e R$ 20.000.
- API não retorna o número completo do cartão; mantém apenas hash e últimos quatro dígitos.

## Antes de entregar
1. Execute os comandos e confirme que a API inicia sem erros.
2. Gere e confira `database/BancoAula.sql` usando o comando indicado em `database/README.md`.
3. Teste os endpoints no Swagger.
4. Faça commits e branches reais no GitHub conforme a rubrica do curso.
5. Grave o vídeo de apresentação exigido pelo curso.

## Observações técnicas
Este é um projeto acadêmico inicial. Antes de uso real, seriam necessários testes automatizados, autenticação/autorização, idempotência, controles contra concorrência e revisão de segurança. O número do cartão é gerado e armazenado como hash; por segurança, a API não o exibe novamente.
