# Banco de dados

O projeto usa SQL Server e Entity Framework Core 8.

Após instalar o .NET 8 SDK e a ferramenta EF, execute na pasta `BancoAula.Api`:

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet ef migrations script -o ../database/BancoAula.sql
```

O arquivo `BancoAula.sql` será gerado a partir das migrations aplicadas ao modelo atual. Não execute o script em produção sem revisar a conexão e os dados.
