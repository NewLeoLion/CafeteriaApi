using CafeteriaApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaApi.Infra.Data.Seeds;

public static class SeedData
{
    public static void ApplySeeds(ModelBuilder modelBuilder)
    {
        // Cafes
        var cafes = new List<Cafe>
        {
            new Cafe { Id = 1, Nome = "Espresso", Descricao = "Café espresso forte e encorpado.", PrecoBase = 3.50m, ImagemUrl = "https://img.freepik.com/fotos-gratis/o-close-up-do-cafe-fresco-classico-classico-serviu-na-superficie-escura_1220-5376.jpg" },
            new Cafe { Id = 2, Nome = "Latte", Descricao = "Leite vaporizado com uma dose de espresso.", PrecoBase = 6.00m, ImagemUrl = "https://img.freepik.com/fotos-gratis/xicara-de-cappuccino-com-graos-de-cafe-na-mesa_141793-1050.jpg" },
            new Cafe { Id = 3, Nome = "Cappuccino", Descricao = "Espresso com leite e espuma cremosa.", PrecoBase = 6.50m, ImagemUrl = "https://img.freepik.com/fotos-gratis/bolo-de-chocolate-em-forma-de-coracao-e-cafe_501050-204.jpg" },
            new Cafe { Id = 4, Nome = "Americano", Descricao = "Espresso diluído em água quente.", PrecoBase = 4.50m, ImagemUrl = "https://img.freepik.com/fotos-gratis/taca-de-cafe-expresso-dupla-com-pauzinhos-de-canela-e-graos-de-cafe-em-uma-tabua-de-madeira_181624-57625.jpg" },
            new Cafe { Id = 5, Nome = "Mocha", Descricao = "Café com chocolate e leite.", PrecoBase = 7.00m, ImagemUrl = "https://img.freepik.com/fotos-gratis/latte-de-cardamomo-com-especiarias_23-2151961965.jpg" },
            new Cafe { Id = 6, Nome = "Macchiato", Descricao = "Espresso marcado com uma pequena quantidade de leite.", PrecoBase = 5.00m, ImagemUrl = "https://img.freepik.com/fotos-gratis/latte-macchiato-leite-de-cafe-preto-espuma-de-leite-expresso_141793-4470.jpg" },
            new Cafe { Id = 7, Nome = "Flat White", Descricao = "Espresso com leite texturizado (mais denso que o latte).", PrecoBase = 6.50m, ImagemUrl = "https://img.freepik.com/fotos-premium/vista-de-alto-angulo-do-cafe-na-mesa_1048944-28743502.jpg" },
            new Cafe { Id = 8, Nome = "Cortado", Descricao = "Espresso com pequena quantidade de leite para cortar a acidez.", PrecoBase = 4.75m, ImagemUrl = "https://img.freepik.com/fotos-gratis/close-up-de-uma-bebida-de-chocolate-espumoso-em-um-copo-em-uma-mesa-de-madeira_181624-28427.jpg" },
            new Cafe { Id = 9, Nome = "Affogato", Descricao = "Sobremesa de sorvete com espresso quente.", PrecoBase = 8.00m, ImagemUrl = "https://img.freepik.com/fotos-gratis/close-up-cafe-fresco-despejando-vidro_23-2148463965.jpg" },
            new Cafe { Id = 10, Nome = "Irish Coffee", Descricao = "Café com uísque e chantilly (para adultos).", PrecoBase = 10.00m, ImagemUrl = "https://img.freepik.com/fotos-gratis/um-coquetel-de-cafe-com-gelo-e-sementes-de-cafe-na-mesa-cinza-para-beber-um-coquetel-de-suco_140725-25965.jpg" }
        };

        modelBuilder.Entity<Cafe>().HasData(cafes);

        // Tamanhos: pequeno, medio, grande
        var tamanhos = new List<TamanhoCafe>();
        int tid = 1;

        // For most cafes, provide all sizes
        var cafesWithAllSizes = new[] { 1, 2, 3, 4, 5, 6, 7, 8 };
        foreach (var cafeId in cafesWithAllSizes)
        {
            tamanhos.Add(new TamanhoCafe { Id = tid++, CafeId = cafeId, Tamanho = "Pequeno", PrecoAdicional = 0.00m });
            tamanhos.Add(new TamanhoCafe { Id = tid++, CafeId = cafeId, Tamanho = "Médio", PrecoAdicional = 1.50m });
            tamanhos.Add(new TamanhoCafe { Id = tid++, CafeId = cafeId, Tamanho = "Grande", PrecoAdicional = 2.50m });
        }

        // Affogato: single size (Médio)
        tamanhos.Add(new TamanhoCafe { Id = tid++, CafeId = 9, Tamanho = "Médio", PrecoAdicional = 0.00m });

        // Irish Coffee: single size (Médio) and alcoólico — price included
        tamanhos.Add(new TamanhoCafe { Id = tid++, CafeId = 10, Tamanho = "Médio", PrecoAdicional = 0.00m });

        modelBuilder.Entity<TamanhoCafe>().HasData(tamanhos);
    }
}
