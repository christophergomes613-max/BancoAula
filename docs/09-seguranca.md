# Considerações de segurança

Este projeto tem finalidade acadêmica.

Pontos implementados:
- O número completo do cartão não é retornado pela API.
- O cartão armazena hash e últimos quatro dígitos.
- Transferências utilizam transação de banco de dados.
- Erros inesperados não expõem detalhes internos ao cliente.

Melhorias necessárias antes de uso real:
- Autenticação e autorização.
- Gestão segura de segredos e connection strings.
- Testes automatizados.
- Proteção contra concorrência e repetição de operações.
- Auditoria e monitoramento.
