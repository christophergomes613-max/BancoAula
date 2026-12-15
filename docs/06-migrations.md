# Migrations

As migrations versionam a estrutura do banco de dados.

Para listar:
dotnet ef migrations list --project BancoAula.Api

Para criar uma nova migration:
dotnet ef migrations add NomeDaMigration --project BancoAula.Api

Para gerar um script SQL:
dotnet ef migrations script --project BancoAula.Api -o database/BancoAula.sql

Para aplicar em um SQL Server configurado:
dotnet ef database update --project BancoAula.Api

A aplicação depende de uma instância SQL Server acessível.
