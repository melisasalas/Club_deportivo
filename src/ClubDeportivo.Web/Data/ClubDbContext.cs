using ClubDeportivo.Web.Models.Entidades;
using ClubDeportivo.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Data;

public class ClubDbContext : DbContext
{
    public ClubDbContext(DbContextOptions<ClubDbContext> options) : base(options) { }

    public DbSet<Socio> Socios => Set<Socio>();
    public DbSet<Cuota> Cuotas => Set<Cuota>();
    public DbSet<Pago> Pagos => Set<Pago>();

    // Vistas SQL (solo lectura)
    public DbSet<SaldoSocioVM> SaldoSocios => Set<SaldoSocioVM>();
    public DbSet<CuotaVencidaImpagaVM> CuotasVencidasImpagas => Set<CuotaVencidaImpagaVM>();
    public DbSet<ResumenCobroVM> ResumenCobro => Set<ResumenCobroVM>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Socio>(e =>
        {
            e.ToTable("socio");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(120).IsRequired();
            e.Property(x => x.CuotasTolerancia).HasColumnName("cuotas_tolerancia");
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        mb.Entity<Cuota>(e =>
        {
            e.ToTable("cuota");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SocioId).HasColumnName("socio_id");
            e.Property(x => x.Periodo).HasColumnName("periodo").HasMaxLength(7).IsRequired();
            e.Property(x => x.FechaVencimiento).HasColumnName("vencimiento");
            e.Property(x => x.Monto).HasColumnName("monto").HasPrecision(12, 2);
            e.HasOne(x => x.Socio).WithMany(s => s.Cuotas).HasForeignKey(x => x.SocioId);
            e.HasIndex(x => new { x.SocioId, x.Periodo }).IsUnique();
        });

        mb.Entity<Pago>(e =>
        {
            e.ToTable("pago");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CuotaId).HasColumnName("cuota_id");
            e.Property(x => x.FechaPago).HasColumnName("fecha_pago");
            e.Property(x => x.Monto).HasColumnName("monto").HasPrecision(12, 2);
            e.HasOne(x => x.Cuota).WithOne(c => c.Pago).HasForeignKey<Pago>(p => p.CuotaId);
            e.HasIndex(x => x.CuotaId).IsUnique();
        });

        mb.Entity<SaldoSocioVM>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_saldo_socios");
            e.Property(x => x.SocioId).HasColumnName("socio_id");
            e.Property(x => x.Socio).HasColumnName("socio");
            e.Property(x => x.CuotasTolerancia).HasColumnName("cuotas_tolerancia");
            e.Property(x => x.CuotasVencidas).HasColumnName("cuotas_vencidas");
            e.Property(x => x.EnAlerta).HasColumnName("en_alerta");
            e.Property(x => x.Brecha).HasColumnName("brecha");
        });

        mb.Entity<CuotaVencidaImpagaVM>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_cuotas_vencidas_impagas");
            e.Property(x => x.CuotaId).HasColumnName("cuota_id");
            e.Property(x => x.SocioId).HasColumnName("socio_id");
            e.Property(x => x.Socio).HasColumnName("socio");
            e.Property(x => x.Periodo).HasColumnName("periodo");
            e.Property(x => x.Vencimiento).HasColumnName("vencimiento");
            e.Property(x => x.Monto).HasColumnName("monto");
        });

        mb.Entity<ResumenCobroVM>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_resumen_alertas");
            e.Property(x => x.SociosEnAlerta).HasColumnName("socios_en_alerta");
            e.Property(x => x.BrechaTotal).HasColumnName("brecha_total");
        });
    }
}