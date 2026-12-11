using DistribuidoraApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Data
{
    // Hereda de DbContext (EF Core), que proporciona la funcionalidad para interactuar con la base de datos.
    public class DistribuidoraDbContext : DbContext
    {
        public DistribuidoraDbContext(DbContextOptions<DistribuidoraDbContext> dbContextOptions) : base(dbContextOptions)
        {
        }

        // ── Maestros ──
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<UnidadMedida> UnidadesMedida { get; set; }
        public DbSet<TipoIva> TiposIva { get; set; }

        // ── Pedidos de venta ──
        public DbSet<PedidoVenta> PedidosVenta { get; set; }
        public DbSet<LineaPedidoVenta> LineasPedidoVenta { get; set; }
        public DbSet<PedidoVentaImpuesto> PedidosVentaImpuestos { get; set; }

        // ── Pedidos de compra ──
        public DbSet<PedidoCompra> PedidosCompra { get; set; }
        public DbSet<LineaPedidoCompra> LineasPedidoCompra { get; set; }
        public DbSet<PedidoCompraImpuesto> PedidosCompraImpuestos { get; set; }

        // ── Stock ──
        public DbSet<MovimientoStock> MovimientosStock { get; set; }

        // Convenciones globales
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Todos los decimal serán decimal(18,2) salvo que se indique otra cosa
            configurationBuilder.Properties<decimal>().HavePrecision(18, 2);

            // Los enums se guardan como texto en lugar de números
            configurationBuilder.Properties<EstadoPedido>().HaveConversion<string>().HaveMaxLength(20);
            configurationBuilder.Properties<TipoMovimiento>().HaveConversion<string>().HaveMaxLength(20);
            configurationBuilder.Properties<RegimenIva>().HaveConversion<string>().HaveMaxLength(30);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ════════════ RELACIONES POR CÓDIGO ════════════
            // (HasPrincipalKey convierte el código en clave alternativa: único y no modificable)

            // Producto → Categoria
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria).WithMany(c => c.Productos)
                .HasForeignKey(p => p.CodigoCategoria).HasPrincipalKey(c => c.CodigoCategoria);

            // Producto → UnidadMedida
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.UnidadMedida).WithMany()
                .HasForeignKey(p => p.CodigoMedida).HasPrincipalKey(u => u.CodigoMedida);

            // Producto → TipoIva
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.TipoIva).WithMany()
                .HasForeignKey(p => p.CodigoIva).HasPrincipalKey(t => t.CodigoIva);

            // PedidoVenta → Cliente
            modelBuilder.Entity<PedidoVenta>()
                .HasOne(p => p.Cliente).WithMany(c => c.PedidosVenta)
                .HasForeignKey(p => p.CodigoCliente).HasPrincipalKey(c => c.CodigoCliente);

            // PedidoCompra → Proveedor
            modelBuilder.Entity<PedidoCompra>()
                .HasOne(p => p.Proveedor).WithMany(pr => pr.PedidosCompra)
                .HasForeignKey(p => p.CodigoProveedor).HasPrincipalKey(pr => pr.CodigoProveedor);

            // LineaPedidoVenta → Producto y TipoIva
            modelBuilder.Entity<LineaPedidoVenta>()
                .HasOne(l => l.Producto).WithMany()
                .HasForeignKey(l => l.CodigoProducto).HasPrincipalKey(p => p.CodigoProducto);

            modelBuilder.Entity<LineaPedidoVenta>()
                .HasOne(l => l.TipoIva).WithMany()
                .HasForeignKey(l => l.CodigoIva).HasPrincipalKey(t => t.CodigoIva);

            // LineaPedidoCompra → Producto y TipoIva
            modelBuilder.Entity<LineaPedidoCompra>()
                .HasOne(l => l.Producto).WithMany()
                .HasForeignKey(l => l.CodigoProducto).HasPrincipalKey(p => p.CodigoProducto);

            modelBuilder.Entity<LineaPedidoCompra>()
                .HasOne(l => l.TipoIva).WithMany()
                .HasForeignKey(l => l.CodigoIva).HasPrincipalKey(t => t.CodigoIva);

            // MovimientoStock → Producto
            modelBuilder.Entity<MovimientoStock>()
                .HasOne(m => m.Producto).WithMany()
                .HasForeignKey(m => m.CodigoProducto).HasPrincipalKey(p => p.CodigoProducto);

            //// MovimientoStock → pedido que lo originó (opcional, por Id)
            modelBuilder.Entity<MovimientoStock>()
                .HasOne(m => m.PedidoVenta).WithMany()
                .HasForeignKey(m => m.PedidoVentaId);

            modelBuilder.Entity<MovimientoStock>()
                .HasOne(m => m.PedidoCompra).WithMany()
                .HasForeignKey(m => m.PedidoCompraId);

            // ════════════ ÍNDICES ÚNICOS ════════════
            // (Los códigos de Producto, Cliente, Proveedor, Categoria, UnidadMedida y TipoIva
            //  ya son únicos por ser claves alternativas)
            modelBuilder.Entity<Cliente>().HasIndex(c => c.NifCif).IsUnique();
            modelBuilder.Entity<Proveedor>().HasIndex(p => p.NifCif).IsUnique();
            modelBuilder.Entity<PedidoVenta>().HasIndex(p => p.Numero).IsUnique();
            modelBuilder.Entity<PedidoCompra>().HasIndex(p => p.Numero).IsUnique();

            // ════════════ VALORES POR DEFECTO ════════════
            // (para los registros que ya existen al aplicar la migración)
            modelBuilder.Entity<Producto>().Property(p => p.CodigoIva).HasDefaultValue("G");
            modelBuilder.Entity<Cliente>().Property(c => c.RegimenIva).HasDefaultValue(RegimenIva.General);
            modelBuilder.Entity<Proveedor>().Property(p => p.RegimenIva).HasDefaultValue(RegimenIva.General);

            // ════════════ PRECISIÓN ════════════

            // Cantidades: 3 decimales (kg, litros...)
            modelBuilder.Entity<Producto>().Property(p => p.StockActual).HasPrecision(18, 3);
            modelBuilder.Entity<Producto>().Property(p => p.StockMinimo).HasPrecision(18, 3);
            modelBuilder.Entity<LineaPedidoVenta>().Property(l => l.Cantidad).HasPrecision(18, 3);
            modelBuilder.Entity<LineaPedidoCompra>().Property(l => l.Cantidad).HasPrecision(18, 3);
            modelBuilder.Entity<MovimientoStock>().Property(m => m.Cantidad).HasPrecision(18, 3);

            // Porcentajes: hasta 999,99
            modelBuilder.Entity<TipoIva>().Property(t => t.PorcentajeIva).HasPrecision(5, 2);
            modelBuilder.Entity<TipoIva>().Property(t => t.PorcentajeRecargo).HasPrecision(5, 2);

            modelBuilder.Entity<LineaPedidoVenta>().Property(l => l.PorcentajeDescuento).HasPrecision(5, 2);
            modelBuilder.Entity<LineaPedidoVenta>().Property(l => l.PorcentajeIva).HasPrecision(5, 2);
            modelBuilder.Entity<LineaPedidoVenta>().Property(l => l.PorcentajeRecargo).HasPrecision(5, 2);

            modelBuilder.Entity<LineaPedidoCompra>().Property(l => l.PorcentajeDescuento).HasPrecision(5, 2);
            modelBuilder.Entity<LineaPedidoCompra>().Property(l => l.PorcentajeIva).HasPrecision(5, 2);
            modelBuilder.Entity<LineaPedidoCompra>().Property(l => l.PorcentajeRecargo).HasPrecision(5, 2);

            modelBuilder.Entity<PedidoVentaImpuesto>().Property(i => i.PorcentajeIva).HasPrecision(5, 2);
            modelBuilder.Entity<PedidoVentaImpuesto>().Property(i => i.PorcentajeRecargo).HasPrecision(5, 2);
            modelBuilder.Entity<PedidoCompraImpuesto>().Property(i => i.PorcentajeIva).HasPrecision(5, 2);
            modelBuilder.Entity<PedidoCompraImpuesto>().Property(i => i.PorcentajeRecargo).HasPrecision(5, 2);

            // ════════════ BORRADO ════════════

            // Por defecto, nunca en cascada
            foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
                fk.DeleteBehavior = DeleteBehavior.Restrict;

            // Excepción: al borrar un pedido se borran sus líneas y su desglose
            // (va DESPUÉS del bucle para que no lo sobrescriba)
            modelBuilder.Entity<PedidoVenta>()
                .HasMany(p => p.Lineas).WithOne(l => l.PedidoVenta)
                .HasForeignKey(l => l.PedidoVentaId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PedidoVenta>()
                .HasMany(p => p.Impuestos).WithOne(i => i.PedidoVenta)
                .HasForeignKey(i => i.PedidoVentaId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PedidoCompra>()
                .HasMany(p => p.Lineas).WithOne(l => l.PedidoCompra)
                .HasForeignKey(l => l.PedidoCompraId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PedidoCompra>()
                .HasMany(p => p.Impuestos).WithOne(i => i.PedidoCompra)
                .HasForeignKey(i => i.PedidoCompraId).OnDelete(DeleteBehavior.Cascade);

            // ════════════ DATOS INICIALES ════════════

            // Tipos de IVA
            modelBuilder.Entity<TipoIva>().HasData(
                new TipoIva { Id = Guid.Parse("3d9b1e40-7a2c-4c11-9e5f-6b7a8c9d0e01"), CodigoIva = "G", Descripcion = "General", PorcentajeIva = 21m, PorcentajeRecargo = 5.2m },
                new TipoIva { Id = Guid.Parse("3d9b1e40-7a2c-4c11-9e5f-6b7a8c9d0e02"), CodigoIva = "R", Descripcion = "Reducido", PorcentajeIva = 10m, PorcentajeRecargo = 1.4m },
                new TipoIva { Id = Guid.Parse("3d9b1e40-7a2c-4c11-9e5f-6b7a8c9d0e03"), CodigoIva = "SR", Descripcion = "Superreducido", PorcentajeIva = 4m, PorcentajeRecargo = 0.5m },
                new TipoIva { Id = Guid.Parse("3d9b1e40-7a2c-4c11-9e5f-6b7a8c9d0e04"), CodigoIva = "EX", Descripcion = "Exento", PorcentajeIva = 0m, PorcentajeRecargo = 0m }
            );

            // Unidades de medida
            modelBuilder.Entity<UnidadMedida>().HasData(
                new UnidadMedida { Id = Guid.Parse("8a1f0c52-3b6e-4d2a-9f1e-1a2b3c4d5e01"), CodigoMedida = "UD", Nombre = "Unidad" },
                new UnidadMedida { Id = Guid.Parse("8a1f0c52-3b6e-4d2a-9f1e-1a2b3c4d5e02"), CodigoMedida = "KG", Nombre = "Kilogramo" },
                new UnidadMedida { Id = Guid.Parse("8a1f0c52-3b6e-4d2a-9f1e-1a2b3c4d5e03"), CodigoMedida = "L", Nombre = "Litro" },
                new UnidadMedida { Id = Guid.Parse("8a1f0c52-3b6e-4d2a-9f1e-1a2b3c4d5e04"), CodigoMedida = "CAJA", Nombre = "Caja" }
            );

            // Categoría por defecto
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = Guid.Parse("5c2e7a10-9d4b-4f61-8b3a-0e1f2a3b4c01"), CodigoCategoria = "GEN", Nombre = "General" }
            );
        }
    }
}