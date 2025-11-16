using CafeteriaApi.Interfaces;
using CafeteriaApi.Models.Request;
using CafeteriaApi.Models.Response;
using Microsoft.AspNetCore.Mvc;
using CafeteriaApi.Constants;
using CafeteriaApi.Endpoints.Base;
using CafeteriaApi.Mappers;

namespace CafeteriaApi.Endpoints;

public static class PedidosEndpoints
{
    public static void MapPedidosEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/pedidos").WithTags("Pedidos");

        group.MapPost("", CreatePedido)
            .RequireAuthorization()
            .Produces<Result<PedidoResponseWithStatus>>(StatusCodes.Status201Created)
            .Produces<Result>(StatusCodes.Status400BadRequest)
            .WithSummary("Cria um pedido")
            .WithDescription("Cria um novo pedido para o cliente autenticado.");

        group.MapGet("", GetPedidos)
            .RequireAuthorization()
            .Produces<Result<IEnumerable<PedidoResponseWithStatus>>>(StatusCodes.Status200OK)
            .WithSummary("Lista pedidos do cliente")
            .WithDescription("Lista todos os pedidos do cliente autenticado.");

        group.MapGet("/{id:int}", GetPedidoById)
            .RequireAuthorization()
            .Produces<Result<PedidoResponseWithStatus>>(StatusCodes.Status200OK)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status403Forbidden)
            .WithSummary("Obtém pedido por id")
            .WithDescription("Obtém os detalhes de um pedido por id, respeitando autorização.");

        group.MapPut("/{id:int}/status", UpdatePedidoStatus)
            .RequireAuthorization(Policies.AdminPolicy)
            .Produces<Result<PedidoResponseWithStatus>>(StatusCodes.Status200OK)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .WithSummary("Atualiza status do pedido")
            .WithDescription("Atualiza o status do pedido (somente Admin).");
    }

    private static async Task<IResult> CreatePedido(
        [FromServices] IPedidoService pedidoService, 
        [FromBody] CreatePedidoRequest req, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var clienteId = BaseEndpoint.ExtractClienteIdFromClaims(user);
        if (clienteId is null)
            return Results.BadRequest(Result.Fail("Cliente ID not found in token"));

        var pedido = await pedidoService.CreateAsync(clienteId.Value, req);
        var resp = EntityToResponseMapper.ToPedidoResponseWithStatus(pedido);

        return Results.Created($"/api/pedidos/{pedido.Id}", Result<PedidoResponseWithStatus>.Success(resp));
    }

    private static async Task<IResult> GetPedidos(
        [FromServices] IPedidoService pedidoService, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var clienteId = BaseEndpoint.ExtractClienteIdFromClaims(user);
        if (clienteId is null)
            return Results.BadRequest(Result.Fail("Cliente ID not found in token"));

        var pedidos = await pedidoService.ListByClienteAsync(clienteId.Value);
        var list = EntityToResponseMapper.ToPedidoResponseWithStatusList(pedidos);

        return Results.Ok(Result<IEnumerable<PedidoResponseWithStatus>>.Success(list));
    }

    private static async Task<IResult> GetPedidoById(
        [FromServices] IPedidoService pedidoService, 
        int id, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var pedido = await pedidoService.GetByIdAsync(id);
        if (pedido is null) 
            return Results.NotFound(Result.Fail("Pedido não encontrado"));

        if (!BaseEndpoint.IsAuthorizedForResource(user, pedido.ClienteId, Roles.Admin))
            return Results.Forbid();

        var resp = EntityToResponseMapper.ToPedidoResponseWithStatus(pedido);
        return Results.Ok(Result<PedidoResponseWithStatus>.Success(resp));
    }

    private static async Task<IResult> UpdatePedidoStatus(
        [FromServices] IPedidoService pedidoService, 
        int id, 
        [FromBody] UpdatePedidoStatusRequest req)
    {
        var pedido = await pedidoService.UpdateStatusAsync(id, req.NovoStatus);
        if (pedido is null)
            return Results.NotFound(Result.Fail("Pedido não encontrado"));

        var resp = EntityToResponseMapper.ToPedidoResponseWithStatus(pedido);
        return Results.Ok(Result<PedidoResponseWithStatus>.Success(resp));
    }
}
