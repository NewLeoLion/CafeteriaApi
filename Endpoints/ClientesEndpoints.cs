using CafeteriaApi.Constants;
using CafeteriaApi.Endpoints.Base;
using CafeteriaApi.Interfaces;
using CafeteriaApi.Models.Request;
using CafeteriaApi.Models.Response;
using Microsoft.AspNetCore.Mvc;
using CafeteriaApi.Mappers;

namespace CafeteriaApi.Endpoints;

public static class ClientesEndpoints
{
    public static void MapClientesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/clientes").WithTags("Clientes");

        group.MapPut("/{id:int}", UpdateCliente)
            .RequireAuthorization()
            .Produces<Result<ClienteResponse>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status403Forbidden)
            .WithSummary("Atualiza cliente");

        group.MapGet("/{id:int}", GetClienteById)
            .RequireAuthorization()
            .Produces<Result<ClienteResponse>>(StatusCodes.Status200OK)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status403Forbidden)
            .WithSummary("Obtém cliente por id");

        group.MapPost("", CreateCliente)
            .RequireAuthorization(Policies.AdminPolicy)
            .Produces<Result<ClienteResponse>>(StatusCodes.Status201Created)
            .WithSummary("Cria cliente (Admin)");

        group.MapGet("", GetAllClientes)
            .RequireAuthorization(Policies.AdminPolicy)
            .Produces<Result<IEnumerable<ClienteResponse>>>(StatusCodes.Status200OK)
            .WithSummary("Lista clientes (Admin)");

        group.MapGet("/{id:int}/enderecos", GetEnderecos)
            .RequireAuthorization()
            .Produces<Result<IEnumerable<EnderecoResponseDetailed>>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status403Forbidden)
            .WithSummary("Lista endereços do cliente");

        group.MapPost("/{id:int}/enderecos", AddEndereco)
            .RequireAuthorization()
            .Produces<Result<EnderecoResponseDetailed>>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status403Forbidden)
            .WithSummary("Adiciona endereço ao cliente");
    }

    private static async Task<IResult> CreateCliente(
        [FromServices] IClienteService clienteService, 
        [FromBody] CreateClienteRequest req)
    {
        var cliente = await clienteService.CreateAsync(req);
        var resp = EntityToResponseMapper.ToClienteResponse(cliente);
        return Results.Created($"/api/clientes/{cliente.Id}", Result<ClienteResponse>.Success(resp));
    }

    private static async Task<IResult> UpdateCliente(
        [FromServices] IClienteService clienteService, 
        int id, 
        [FromBody] UpdateClienteRequest req, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        if (!BaseEndpoint.IsAuthorizedForResource(user, id, Roles.Admin))
            return Results.Forbid();

        var cliente = await clienteService.UpdateAsync(id, req);
        var resp = EntityToResponseMapper.ToClienteResponse(cliente);
        return Results.Ok(Result<ClienteResponse>.Success(resp));
    }

    private static async Task<IResult> GetClienteById(
        [FromServices] IClienteService clienteService, 
        int id, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        if (!BaseEndpoint.IsAuthorizedForResource(user, id, Roles.Admin))
            return Results.Forbid();

        var cliente = await clienteService.GetByIdAsync(id);
        if (cliente is null) 
            return Results.NotFound(Result.Fail("Cliente não encontrado"));

        var resp = EntityToResponseMapper.ToClienteResponse(cliente);
        return Results.Ok(Result<ClienteResponse>.Success(resp));
    }

    private static async Task<IResult> GetAllClientes([FromServices] IClienteService clienteService)
    {
        var clientes = await clienteService.ListAsync();
        var list = EntityToResponseMapper.ToClienteResponseList(clientes);
        return Results.Ok(Result<IEnumerable<ClienteResponse>>.Success(list));
    }

    private static async Task<IResult> GetEnderecos(
        [FromServices] IClienteService clienteService, 
        int id, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        if (!BaseEndpoint.IsAuthorizedForResource(user, id, Roles.Admin))
            return Results.Forbid();

        var enderecos = await clienteService.ListEnderecosAsync(id);
        var list = EntityToResponseMapper.ToEnderecoResponseDetailedList(enderecos);
        return Results.Ok(Result<IEnumerable<EnderecoResponseDetailed>>.Success(list));
    }

    private static async Task<IResult> AddEndereco(
        [FromServices] IClienteService clienteService, 
        int id, 
        [FromBody] CreateEnderecoRequest req, 
        System.Security.Claims.ClaimsPrincipal user)
    {
        if (!BaseEndpoint.IsAuthorizedForResource(user, id, Roles.Admin))
            return Results.Forbid();

        var endereco = await clienteService.AddEnderecoAsync(id, req);
        var resp = EntityToResponseMapper.ToEnderecoResponseDetailed(endereco);
        return Results.Created($"/api/clientes/{id}/enderecos/{endereco.Id}", Result<EnderecoResponseDetailed>.Success(resp));
    }
}
