using CafeteriaApi.Constants;
using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Infra.Data.Seeds;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaApi.Infra.Data;

public class CafeteriaDbContext : DbContext
{
    public CafeteriaDbContext(DbContextOptions<CafeteriaDbContext> options) : base(options) { }

    public virtual DbSet<Cliente> Clientes { get; set; } = null!;
    public virtual DbSet<Endereco> Enderecos { get; set; } = null!;
    public virtual DbSet<Cafe> Cafes { get; set; } = null!;
    public virtual DbSet<TamanhoCafe> TamanhosCafe { get; set; } = null!;
    public virtual DbSet<StatusPedido> StatusPedidos { get; set; } = null!;
    public virtual DbSet<Pedido> Pedidos { get; set; } = null!;
    public virtual DbSet<ItemPedido> ItensPedido { get; set; } = null!;
    public virtual DbSet<Pagamento> Pagamentos { get; set; } = null!;
    public virtual DbSet<PagamentoPix> PagamentosPix { get; set; } = null!;
    public virtual DbSet<PagamentoCartao> PagamentosCartao { get; set; } = null!;
    public virtual DbSet<Usuario> Usuarios { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure inheritance discriminator for Pagamento
        modelBuilder.Entity<Pagamento>()
            .HasDiscriminator<string>("PagamentoTipo")
            .HasValue<PagamentoPix>("Pix")
            .HasValue<PagamentoCartao>("Cartao");

        // Usuario
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.Role)
            .HasMaxLength(50)
            .HasDefaultValue(Roles.User);

        // Cafe constraints
        modelBuilder.Entity<Cafe>(b =>
        {
            b.Property(c => c.Nome).IsRequired().HasMaxLength(200);
            b.Property(c => c.Descricao).HasMaxLength(1000);
            b.Property(c => c.ImagemUrl).HasMaxLength(500);
            b.Property(c => c.PrecoBase).HasColumnType("decimal(18,2)");
        });

        // TamanhoCafe constraints
        modelBuilder.Entity<TamanhoCafe>(b =>
        {
            b.Property(t => t.Tamanho).IsRequired().HasMaxLength(50);
            b.Property(t => t.PrecoAdicional).HasColumnType("decimal(18,2)");
        });

        // StatusPedido constraints and seed
        modelBuilder.Entity<StatusPedido>(b =>
        {
            b.Property(s => s.Nome).IsRequired().HasMaxLength(50);
            b.Property(s => s.Descricao).HasMaxLength(500);
        });

        var statusPedidos = new List<StatusPedido>
        {
            new StatusPedido { Id = 1, Nome = "AGUARDANDO_PAGAMENTO", Descricao = "Pedido criado, aguardando pagamento" },
            new StatusPedido { Id = 2, Nome = "EM_PREPARACAO", Descricao = "Pagamento confirmado, pedido em preparação" },
            new StatusPedido { Id = 3, Nome = "ENVIADO", Descricao = "Pedido enviado para entrega" },
            new StatusPedido { Id = 4, Nome = "CONCLUIDO", Descricao = "Pedido entregue com sucesso" }
        };

        modelBuilder.Entity<StatusPedido>().HasData(statusPedidos);

        // ItemPedido price precision
        modelBuilder.Entity<ItemPedido>(b =>
        {
            b.Property(i => i.PrecoUnitario).HasColumnType("decimal(18,2)");
        });

        // Pagamento value precision
        modelBuilder.Entity<Pagamento>(b =>
        {
            b.Property(p => p.Valor).HasColumnType("decimal(18,2)");
        });

        // Pedido relationships - prevent multiple cascade delete paths
        modelBuilder.Entity<Pedido>(b =>
        {
            b.HasOne(p => p.Endereco)
                .WithMany()
                .HasForeignKey(p => p.EnderecoId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne(p => p.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne(p => p.StatusPedido)
                .WithMany(s => s.Pedidos)
                .HasForeignKey(p => p.StatusPedidoId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            // Set default status to AGUARDANDO_PAGAMENTO on insert
            b.Property(p => p.StatusPedidoId)
                .HasDefaultValue(1);
        });

        // Endereco relationship to Cliente (no cascade to avoid multiple paths)
        modelBuilder.Entity<Endereco>(b =>
        {
            b.HasOne(e => e.Cliente)
                .WithMany(c => c.Enderecos)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        // Seed default admin user using static values
        var adminPasswordHash = "+Qgop50h5XRIrOarGKEkpw==.2tNlq9RlHY9EMi+hYV9nXOGE4OBa+zU5NAc92b/ARpE=";
        var adminCreatedAt = new DateTime(2025, 11, 15, 17, 15, 0, 952, DateTimeKind.Utc);

        modelBuilder.Entity<Usuario>().HasData(new Usuario
        {
            Id = 1,
            Email = "admin@cafeteria.local",
            PasswordHash = adminPasswordHash,
            ClienteId = null,
            Role = Roles.Admin,
            CreatedAt = adminCreatedAt
        });

        // Apply cafe and tamanho seeds
        SeedData.ApplySeeds(modelBuilder);
    }
}
