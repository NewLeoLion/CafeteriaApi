# Cafeteria API (ASP.NET Core, .NET 10)

API para pedidos de cafeteria com autenticação JWT, pagamento (Pix/Cartão), entregas, clientes e catálogo de cafés.

## Funcionalidades
- Autenticação e autorização (JWT, roles Admin/User)
- Clientes e endereços
- Catálogo de cafés e tamanhos
- Carrinho (in-memory)
- Pedidos com status (Aguardando Pagamento → Em Preparação → Enviado → Concluído)
- Pagamentos (Pix e Cartão)
- Entregas
- Seeds e migrations EF Core
- Swagger com segurança Bearer

## Endpoints (resumo)
- `POST /auth/register` – cria cliente + usuário
- `POST /auth/login` – retorna token JWT
- `GET /auth/me` – dados do usuário
- `GET /api/cafes` – lista cafés (filtro `?search=`)
- `GET /api/cafes/{id}` – detalhe do café
- `POST /api/pedidos` – cria pedido (autenticado)
- `GET /api/pedidos` – lista pedidos do cliente
- `GET /api/pedidos/{id}` – detalhe do pedido
- `PUT /api/pedidos/{id}/status` – admin
- `POST /api/pagamentos/pix` – processa Pix
- `POST /api/pagamentos/cartao` – processa Cartão
- `GET /api/pagamentos/{pedidoId}` – pagamento de um pedido
- `PUT /api/pagamentos/{pedidoId}/confirmar` – confirmar Pix
- `GET /api/entregas/{pedidoId}` – entrega do pedido
- `PUT /api/entregas/{pedidoId}/status` – atualiza entrega
- `GET /api/carrinho` – itens do carrinho
- `POST/PUT/DELETE /api/carrinho` – gerencia carrinho

Documentação detalhada em `Documentacao/ARQUITETURA_MAPPERS.md`.

## Executar localmente
Requisitos: SQL Server, .NET 10 SDK.

1. Configure `appsettings.Development.json` (Jwt/ConnectionStrings)
2. Restaurar e buildar
```bash
dotnet restore
dotnet build
```
3. Executar (aplica migrations automaticamente)
```bash
dotnet run
```
4. Acessar Swagger: `https://localhost:5001/swagger`

## Publicar
```bash
dotnet publish -c Release -o publish
```

## Variáveis de ambiente
- `ConnectionStrings__DefaultConnection`
- `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`

## Contribuição
- Faça fork
- Crie uma branch
- Abra PR com descrição

## Licença
MIT
