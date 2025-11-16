using CafeteriaApi.Endpoints.Base;
using CafeteriaApi.Interfaces;
using CafeteriaApi.Models.Request;
using CafeteriaApi.Models.Response;
using Microsoft.AspNetCore.Mvc;
using CafeteriaApi.Constants;
using CafeteriaApi.Mappers;

namespace CafeteriaApi.Endpoints;

public static class EntregasEndpoints
{
    public static void MapEntregasEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/entregas").WithTags("Entregas");

        group.MapGet("/{pedidoId:int}", GetEntregaByPedido)
            .RequireAuthorization()
            .Produces<Result<EntregaResponse>>(StatusCodes.Status200OK)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status403Forbidden)
            .WithSummary("Obtém entrega por pedido");

        group.MapPut("/{pedidoId:int}/status", UpdateEntregaStatus)
            .RequireAuthorization()
            .Produces<Result<EntregaResponse>>(StatusCodes.Status200OK)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status403Forbidden)
            .WithSummary("Atualiza status da entrega");

        group.MapGet("", ListEntregas)
            .RequireAuthorization()
            .Produces<Result>(StatusCodes.Status200OK)
            .Produces<Result>(StatusCodes.Status400BadRequest)
            .WithSummary("Lista entregas do cliente");
    }

    private static async Task<IResult> GetEntregaByPedido(
        [FromServices] IEntregaService entregaService, 
        [FromServices] IPedidoService pedidoService, 
        int pedidoId, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var entrega = await entregaService.GetByPedidoIdAsync(pedidoId);
        if (entrega is null) return Results.NotFound(Result.Fail("Entrega não encontrada"));

        var pedido = await pedidoService.GetByIdAsync(pedidoId);
        if (pedido is null) return Results.NotFound(Result.Fail("Pedido não encontrado"));

        if (!BaseEndpoint.IsAuthorizedForResource(user, pedido.ClienteId, Roles.Admin))
            return Results.Forbid();

        var resp = EntityToResponseMapper.ToEntregaResponse(entrega);
        return Results.Ok(Result<EntregaResponse>.Success(resp));
    }

    private static async Task<IResult> UpdateEntregaStatus(
        [FromServices] IEntregaService entregaService, 
        [FromServices] IPedidoService pedidoService, 
        int pedidoId, 
        [FromBody] UpdateStatusRequest req, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var pedido = await pedidoService.GetByIdAsync(pedidoId);
        if (pedido is null) return Results.NotFound(Result.Fail("Pedido não encontrado"));

        if (!BaseEndpoint.IsAuthorizedForResource(user, pedido.ClienteId, Roles.Admin))
            return Results.Forbid();

        var entrega = await entregaService.UpdateStatusAsync(pedidoId, req.Status);
        var resp = EntityToResponseMapper.ToEntregaResponse(entrega);

        return Results.Ok(Result<EntregaResponse>.Success(resp));
    }

    private static async Task<IResult> ListEntregas(
        [FromServices] IEntregaService entregaService, 
        [FromQuery] int clienteId)
    {
        // list deliveries for cliente: not implemented; keep previous behavior
        return clienteId > 0 ? Results.Ok(Result.Success()) : Results.BadRequest(Result.Fail("clienteId query required"));
    }
}

public record UpdateStatusRequest(string Status);
