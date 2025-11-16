using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Interfaces;
using CafeteriaApi.Models.Request;
using CafeteriaApi.Models.Response;
using Microsoft.AspNetCore.Mvc;
using CafeteriaApi.Endpoints.Base;
using CafeteriaApi.Constants;
using CafeteriaApi.Mappers;

namespace CafeteriaApi.Endpoints;

public static class PagamentosEndpoints
{
    public static void MapPagamentosEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/pagamentos").WithTags("Pagamentos");

        group.MapPost("/pix", CreatePix)
            .RequireAuthorization()
            .Produces<Result<PagamentoResponse>>(StatusCodes.Status201Created)
            .WithSummary("Processa pagamento Pix");

        group.MapPost("/cartao", CreateCartao)
            .RequireAuthorization()
            .Produces<Result<PagamentoResponse>>(StatusCodes.Status201Created)
            .WithSummary("Processa pagamento Cartão");

        group.MapGet("/{pedidoId:int}", GetPagamentoByPedido)
            .RequireAuthorization()
            .Produces<Result<PagamentoResponse>>(StatusCodes.Status200OK)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .WithSummary("Obtém pagamento por pedido");

        group.MapPut("/{pedidoId:int}/confirmar", ConfirmPix)
            .RequireAuthorization()
            .Produces<Result>(StatusCodes.Status200OK)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .WithSummary("Confirma Pix manualmente");
    }

    private static async Task<IResult> CreatePix(
        [FromServices] IPagamentoService pagamentoService, 
        [FromBody] ProcessPixRequest req)
    {
        var pagamento = await pagamentoService.ProcessPixAsync(req);
        var resp = EntityToResponseMapper.ToPagamentoResponse(pagamento);
        return Results.Created($"/api/pagamentos/{pagamento.Id}", Result<PagamentoResponse>.Success(resp));
    }

    private static async Task<IResult> CreateCartao(
        [FromServices] IPagamentoService pagamentoService, 
        [FromBody] ProcessCartaoRequest req)
    {
        var pagamento = await pagamentoService.ProcessCartaoAsync(req);
        var resp = EntityToResponseMapper.ToPagamentoResponse(pagamento);
        return Results.Created($"/api/pagamentos/{pagamento.Id}", Result<PagamentoResponse>.Success(resp));
    }

    private static async Task<IResult> GetPagamentoByPedido(
        [FromServices] IPagamentoService pagamentoService, 
        [FromServices] IPedidoService pedidoService, 
        int pedidoId, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var pagamento = await pagamentoService.GetByPedidoIdAsync(pedidoId);
        if (pagamento is null) 
            return Results.NotFound(Result.Fail("Pagamento não encontrado"));

        var pedido = await pedidoService.GetByIdAsync(pedidoId);
        if (pedido is null) 
            return Results.NotFound(Result.Fail("Pedido não encontrado"));

        if (!BaseEndpoint.IsAuthorizedForResource(user, pedido.ClienteId, Roles.Admin))
            return Results.Forbid();

        var resp = EntityToResponseMapper.ToPagamentoResponse(pagamento);
        return Results.Ok(Result<PagamentoResponse>.Success(resp));
    }

    private static async Task<IResult> ConfirmPix(
        [FromServices] IPagamentoService pagamentoService, 
        [FromServices] IPedidoService pedidoService, 
        int pedidoId, 
        [FromBody] ConfirmPixRequest req, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var pedido = await pedidoService.GetByIdAsync(pedidoId);
        if (pedido is null) 
            return Results.NotFound(Result.Fail("Pedido não encontrado"));

        if (!BaseEndpoint.IsAuthorizedForResource(user, pedido.ClienteId, Roles.Admin))
            return Results.Forbid();

        var pagamento = await pagamentoService.ConfirmPixAsync(pedidoId, req.CodigoTransacao);
        if (pagamento is null) 
            return Results.NotFound(Result.Fail("Pagamento não encontrado ou não é Pix"));

        return Results.Ok(Result.Success());
    }
}
