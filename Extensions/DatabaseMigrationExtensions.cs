using System.Text.RegularExpressions;
using CafeteriaApi.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaApi.Extensions;

public static class DatabaseMigrationExtensions
{
    /// <summary>
    /// Aplica migrations pendentes e executa scripts SQL adicionais (se houver) ao iniciar a aplicação.
    /// </summary>
    /// <param name="app">WebApplication</param>
    /// <param name="scriptsFolder">Pasta com scripts .sql (opcional)</param>
    public static async Task ApplyMigrationsAndScriptsAsync(this WebApplication app, string? scriptsFolder = null)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseMigration");

        try
        {
            var db = scope.ServiceProvider.GetRequiredService<CafeteriaDbContext>();

            // Cria o banco (se não existir) e aplica todas as migrations pendentes
            logger.LogInformation("Applying database migrations...");
            await db.Database.MigrateAsync();
            logger.LogInformation("Migrations applied successfully.");

            // Executa scripts SQL adicionais (pós-migration)
            if (!string.IsNullOrWhiteSpace(scriptsFolder) && Directory.Exists(scriptsFolder))
            {
                var sqlFiles = Directory.GetFiles(scriptsFolder, "*.sql", SearchOption.TopDirectoryOnly)
                                         .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                                         .ToList();

                foreach (var file in sqlFiles)
                {
                    try
                    {
                        var sql = await File.ReadAllTextAsync(file);
                        foreach (var batch in SplitSqlBatches(sql))
                        {
                            var trimmed = batch.Trim();
                            if (trimmed.Length == 0) continue;
                            await db.Database.ExecuteSqlRawAsync(trimmed);
                        }
                        logger.LogInformation("Executed SQL script: {File}", Path.GetFileName(file));
                    }
                    catch (Exception exFile)
                    {
                        logger.LogError(exFile, "Error executing SQL script {File}", file);
                        // continua para o próximo script
                    }
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to apply database migrations/scripts.");
            throw; // falha no startup para não esconder problema de dados
        }
    }

    // Divide scripts por linhas com GO (case-insensitive) no início da linha
    private static IEnumerable<string> SplitSqlBatches(string sql)
    {
        var pattern = @"^\s*GO\s*;$|^\s*GO\s*$"; // suporta GO e GO; no início da linha
        var parts = Regex.Split(sql, pattern, RegexOptions.Multiline | RegexOptions.IgnoreCase);
        return parts;
    }
}
