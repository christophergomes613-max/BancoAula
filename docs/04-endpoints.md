# Endpoints da API

Base: /api

## Agências
GET, POST: /agencias
GET, PUT, DELETE: /agencias/{id}

## Clientes
GET, POST: /clientes
GET, PUT, DELETE: /clientes/{id}

## Contas
GET, POST: /contas
POST: /contas/{id}/encerrar
POST: /contas/{id}/depositos
POST: /contas/{id}/saques
POST: /contas/transferencias
GET: /contas/{id}/extrato

## Empréstimos
GET, POST: /emprestimos
POST: /emprestimos/parcelas/{parcelaId}/pagar
POST: /emprestimos/{id}/quitar

## Cartões
GET, POST: /cartoes
POST: /cartoes/{id}/compras
GET: /cartoes/{id}/fatura
POST: /cartoes/{id}/bloquear
POST: /cartoes/{id}/desbloquear
POST: /cartoes/{id}/pagar-fatura
