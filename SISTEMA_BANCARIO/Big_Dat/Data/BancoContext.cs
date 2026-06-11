using Microsoft.EntityFrameworkCore;
using SISTEMA_BANCARIO.Big_Dat.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_BANCARIO.Big_Dat.Data
{
    public class BancoContext : DbContext
    {
        // Constructor vacío requerido para inicializar el contexto localmente
        public BancoContext()
        {

        }

        // Constructor con opciones requerido para la inyección de dependencias
        public BancoContext(DbContextOptions<BancoContext> options)
            : base(options)
        {

        }

        // =========================================================================
        // MAPPING DE TABLAS DE LA BASE DE DATOS (DbSet)
        // =========================================================================

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Cuenta> Cuentas { get; set; }

        public DbSet<Prestamo> Prestamos { get; set; }

        public DbSet<Tarjeta> Tarjetas { get; set; }

        // Asegúrate de que en tu entidad 'Movimiento', la propiedad IdMovimiento sea tipo 'long' (BIGINT en SQL)
        public DbSet<Movimiento> Movimientos { get; set; }

        public DbSet<Auditoria> Auditorias { get; set; }

        // MAPEO DE LA VISTA EMPRESARIAL (Solo lectura, sin llave primaria)
        public DbSet<VwResumenFinanciero> VwResumenFinancieros { get; set; }

        // =========================================================================
        // CONFIGURACIÓN DE LA CONEXIÓN (Optimizado para Big Data y Localhost)
        // =========================================================================
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=DESKTOP-F9R69KO\\SQLEXPRESS;Database=BANCO_BIGDATA;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Encrypt=False;");
            }
        }

        // =========================================================================
        // CONFIGURACIÓN DEL MODELO Y RELACIONES (Fluent API)
        // =========================================================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // CORRECCIÓN 1: Forzar mapeo al nombre exacto en singular de la tabla Auditoria en SQL
            modelBuilder.Entity<Auditoria>().ToTable("Auditoria");

            // CORRECCIÓN 2: Configurar la Vista Empresarial como una entidad sin llave (Keyless)
            modelBuilder.Entity<VwResumenFinanciero>()
                .HasNoKey()
                .ToView("VW_ResumenFinanciero");

            // RELACIÓN: CLIENTE -> CUENTAS
            modelBuilder.Entity<Cuenta>()
                .HasOne(c => c.Cliente)
                .WithMany(c => c.Cuentas)
                .HasForeignKey(c => c.IdCliente);

            // RELACIÓN: CLIENTE -> PRESTAMOS
            modelBuilder.Entity<Prestamo>()
                .HasOne(p => p.Cliente)
                .WithMany(c => c.Prestamos)
                .HasForeignKey(p => p.IdCliente);

            // RELACIÓN: CLIENTE -> TARJETAS
            modelBuilder.Entity<Tarjeta>()
                .HasOne(t => t.Cliente)
                .WithMany(c => c.Tarjetas)
                .HasForeignKey(t => t.IdCliente);

            // RELACIÓN: CUENTA -> MOVIMIENTOS
            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.Cuenta)
                .WithMany(c => c.Movimientos)
                .HasForeignKey(m => m.IdCuenta);
        }
    }
}
