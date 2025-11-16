using CafeteriaApi.Constants;
using CafeteriaApi.Endpoints;
using CafeteriaApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// CORS: allow all (any origin, method, header)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

builder.Services.AddEndpointsApiExplorer();

builder.Services
 .AddSettings(builder.Configuration)
 .AddInfrastructure(builder.Configuration)
 .AddJwtAuthentication(builder.Configuration)
 .AddSwaggerDocumentation()
 .AddApplicationServices();


// Add Authorization policies
builder.Services.AddAuthorization(options =>
    options.AddPolicy(Policies.AdminPolicy, policy => policy.RequireRole(Roles.Admin))
);

var app = builder.Build();

app.UseMiddleware<CafeteriaApi.Middleware.ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cafeteria API v1"));

await app.ApplyMigrationsAndScriptsAsync(Path.Combine(AppContext.BaseDirectory, "Infra", "Data", "Scripts"));

//app.UseHttpsRedirection();

// Apply CORS globally (allow all)
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

// Map endpoints
app.MapAuthEndpoints();
app.MapClientesEndpoints();
app.MapCafesEndpoints();
app.MapPedidosEndpoints();
app.MapPagamentosEndpoints();
app.MapEntregasEndpoints();

app.Run();