# Banco de dados

O projeto utiliza SQL Server com Entity Framework Core.

A connection string é configurada em:
BancoAula.Api/appsettings.json

O contexto fica em:
BancoAula.Api/Data/BancoContext.cs

O projeto possui uma migration inicial em BancoAula.Api/Migrations.
O script SQL gerado está em database/BancoAula.sql.

A aplicação do script e a integração com SQL Server ainda precisam ser testadas em uma instância disponível.
