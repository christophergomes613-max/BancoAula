# Tratamento de erros

O middleware ProblemDetailsMiddleware centraliza respostas de exceção.

As exceções RegraNegocioException são convertidas em HTTP 400.
Erros inesperados são convertidos em HTTP 500.

O corpo segue o formato Problem Details, incluindo status, título, detalhe e caminho da requisição.

O detalhe interno de erros inesperados não é exposto ao consumidor da API.
