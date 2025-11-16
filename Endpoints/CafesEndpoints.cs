using CafeteriaApi.Interfaces;
using CafeteriaApi.Models.Response;
using Microsoft.AspNetCore.Mvc;
using CafeteriaApi.Mappers;

namespace CafeteriaApi.Endpoints;

public static class CafesEndpoints
{
    public static void MapCafesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/cafes").WithTags("Cafes");

        group.MapGet("", GetCafes)
            .AllowAnonymous()
            .Produces<Result<IEnumerable<CafeResponse>>>(StatusCodes.Status200OK)
            .WithSummary("Lista cafés")
            .WithDescription("Retorna a lista de cafés disponíveis, pode filtrar por ?search.");

        group.MapGet("/{id:int}", GetCafeById)
            .AllowAnonymous()
            .Produces<Result<CafeResponse>>(StatusCodes.Status200OK)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .WithSummary("Detalhe do café")
            .WithDescription("Retorna o café pelo id informado.");
    }

    private static async Task<IResult> GetCafes(
        [FromServices] ICafeService cafeService, 
        [FromQuery] string? search)
    {
        var cafes = await cafeService.ListAsync(search);
        var resp = EntityToResponseMapper.ToCafeResponseList(cafes);
        return Results.Ok(Result<IEnumerable<CafeResponse>>.Success(resp));
    }

    private static async Task<IResult> GetCafeById(
        [FromServices] ICafeService cafeService, 
        int id)
    {
        var cafe = await cafeService.GetByIdAsync(id);
        if (cafe is null) 
            return Results.NotFound(Result.Fail("Café não encontrado"));

        var resp = EntityToResponseMapper.ToCafeResponse(cafe);
        return Results.Ok(Result<CafeResponse>.Success(resp));
    }
}
