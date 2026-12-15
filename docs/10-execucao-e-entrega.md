# Execução e entrega

## Requisitos
- SDK .NET 8.
- SQL Server acessível.
- Git.

## Compilação
dotnet restore BancoAula.Api
dotnet build BancoAula.Api

## Execução
ASPNETCORE_ENVIRONMENT=Development dotnet run --project BancoAula.Api

Acesse /swagger na URL apresentada pelo terminal.

## Situação da validação
A compilação do projeto foi concluída com sucesso.
A migration inicial e o script SQL foram gerados.
A execução contra SQL Server ainda depende de uma instância disponível.

## Repositório
https://github.com/christophergomes613-max/BancoAula
