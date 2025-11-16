using CafeteriaApi.Interfaces;
using CafeteriaApi.Models.Request;
using CafeteriaApi.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CafeteriaApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth");

        group.MapPost("/register", Register)
            .AllowAnonymous()
            .Produces<Result>(StatusCodes.Status201Created)
            .Produces<Result>(StatusCodes.Status400BadRequest)
            .WithSummary("Registro de usuário");

        group.MapPost("/login", Login)
            .AllowAnonymous()
            .Produces<Result<string>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .WithSummary("Login e emissão de JWT");

        group.MapGet("/me", Me)
            .RequireAuthorization()
            .Produces<Result<ClienteResponse>>(StatusCodes.Status200OK)
            .Produces<Result>(StatusCodes.Status400BadRequest)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .WithSummary("Dados do usuário autenticado");
    }

    private static async Task<IResult> Register([FromServices] IUsuarioService usuarioService, [FromBody] CreateClienteRequest req, [FromServices] IClienteService clienteService, [FromQuery] string? role)
    {
        var cliente = await clienteService.CreateAsync(new CreateClienteRequest(req.Nome, req.Email, req.Cpf, req.DataNascimento, req.Password));
        var user = await usuarioService.CreateAsync(req.Email, req.Password, cliente.Id, role ?? "User");
        return Results.Created($"/api/clientes/{cliente.Id}", Result.Success());
    }

    private static async Task<IResult> Login([FromServices] IUsuarioService usuarioService, [FromServices] IAuthService authService, [FromBody] LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return Results.BadRequest(Result.Fail("Email and password are required"));

        var valid = await usuarioService.ValidateCredentialsAsync(req.Email, req.Password);
        if (!valid) return Results.Unauthorized();

        var user = await usuarioService.GetByEmailAsync(req.Email);
        var clienteId = user?.ClienteId ?? 0;
        var role = user?.Role ?? "User";
        var token = authService.GenerateToken(clienteId, req.Email, role);
        return Results.Ok(Result<string>.Success(token));
    }

    private static async Task<IResult> Me(ClaimsPrincipal user, [FromServices] IClienteService clienteService)
    {
        var clienteIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(clienteIdClaim) || !int.TryParse(clienteIdClaim, out var clienteId))
            return Results.BadRequest(Result.Fail("Invalid token: cliente id not found"));

        var cliente = await clienteService.GetByIdAsync(clienteId);
        if (cliente is null)
            return Results.NotFound(Result.Fail("Cliente not found"));

        var resp = new ClienteResponse(cliente.Id, cliente.Nome, cliente.Email, cliente.Cpf, cliente.DataNascimento);
        return Results.Ok(Result<ClienteResponse>.Success(resp));
    }
}
