# Arquitetura do BancoAula

O projeto utiliza ASP.NET Core 8 com arquitetura em camadas.

- Controllers: recebem as requisições HTTP.
- Services: executam as regras de negócio.
- Repositories: abstraem o acesso aos dados.
- Data: configura o Entity Framework Core.
- Models: representam as entidades bancárias.
- DTOs: definem os dados de entrada e saída.
- Middlewares: centralizam o tratamento de erros.

O objetivo é separar responsabilidades e facilitar manutenção e evolução.
