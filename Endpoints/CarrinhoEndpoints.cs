using CafeteriaApi.Models.Request;
using CafeteriaApi.Models.Response;
using CafeteriaApi.Services;
using Microsoft.AspNetCore.Mvc;
using CafeteriaApi.Endpoints.Base;
using CafeteriaApi.Mappers;

namespace CafeteriaApi.Endpoints;

public static class CarrinhoEndpoints
{
    public static void MapCarrinhoEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/carrinho").WithTags("Carrinho");

        group.MapPost("", AddItem)
            .RequireAuthorization()
            .Produces<Result>(StatusCodes.Status200OK)
            .WithSummary("Adiciona item ao carrinho");

        group.MapPut("/{itemId:int}", UpdateItem)
            .RequireAuthorization()
            .Produces<Result>(StatusCodes.Status200OK)
            .WithSummary("Atualiza item do carrinho");

        group.MapDelete("/{itemId:int}", RemoveItem)
            .RequireAuthorization()
            .Produces<Result>(StatusCodes.Status200OK)
            .WithSummary("Remove item do carrinho");

        group.MapDelete("", ClearCart)
            .RequireAuthorization()
            .Produces<Result>(StatusCodes.Status200OK)
            .WithSummary("Limpa carrinho");

        group.MapGet("", GetCart)
            .RequireAuthorization()
            .Produces<Result<IEnumerable<CartItemResponse>>>(StatusCodes.Status200OK)
            .WithSummary("Lista itens do carrinho");
    }

    private static async Task<IResult> AddItem(
        [FromServices] CarrinhoService carrinhoService, 
        [FromBody] AddCarrinhoRequest req, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var clienteId = BaseEndpoint.ExtractClienteIdFromClaims(user);
        if (clienteId is null)
            return Results.BadRequest(Result.Fail("Cliente ID not found in token"));

        await carrinhoService.AddItemAsync(clienteId.Value, req);
        return Results.Ok(Result.Success());
    }

    private static async Task<IResult> UpdateItem(
        [FromServices] CarrinhoService carrinhoService, 
        int itemId, 
        [FromBody] UpdateCarrinhoItemRequest req, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var clienteId = BaseEndpoint.ExtractClienteIdFromClaims(user);
        if (clienteId is null)
            return Results.BadRequest(Result.Fail("Cliente ID not found in token"));

        await carrinhoService.UpdateItemAsync(clienteId.Value, itemId, req.Quantidade);
        return Results.Ok(Result.Success());
    }

    private static async Task<IResult> RemoveItem(
        [FromServices] CarrinhoService carrinhoService, 
        int itemId, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var clienteId = BaseEndpoint.ExtractClienteIdFromClaims(user);
        if (clienteId is null)
            return Results.BadRequest(Result.Fail("Cliente ID not found in token"));

        await carrinhoService.RemoveItemAsync(clienteId.Value, itemId);
        return Results.Ok(Result.Success());
    }

    private static async Task<IResult> ClearCart(
        [FromServices] CarrinhoService carrinhoService, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var clienteId = BaseEndpoint.ExtractClienteIdFromClaims(user);
        if (clienteId is null)
            return Results.BadRequest(Result.Fail("Cliente ID not found in token"));

        await carrinhoService.ClearCartAsync(clienteId.Value);
        return Results.Ok(Result.Success());
    }

    private static async Task<IResult> GetCart(
        [FromServices] CarrinhoService carrinhoService, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        var clienteId = BaseEndpoint.ExtractClienteIdFromClaims(user);
        if (clienteId is null)
            return Results.BadRequest(Result.Fail("Cliente ID not found in token"));

        var cart = await carrinhoService.GetCartAsync(clienteId.Value);
        var resp = EntityToResponseMapper.ToCartItemResponseList(cart);
        return Results.Ok(Result<IEnumerable<CartItemResponse>>.Success(resp));
    }
}
