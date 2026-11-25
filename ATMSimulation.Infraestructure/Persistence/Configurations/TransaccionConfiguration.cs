using ATMSimulation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATMSimulation.Infraestructure.Persistence.Configurations;

public sealed class TransaccionConfiguration : IEntityTypeConfiguration<Transaccion>
{
    public void Configure(EntityTypeBuilder<Transaccion> builder)
    {
        builder.ToTable("Transacciones", table =>
        {
            table.HasCheckConstraint("CK_Transacciones_MontoRetirado_Positivo", "[MontoRetirado] > 0");
            table.HasCheckConstraint("CK_Transacciones_SaldoPosterior_NoNegativo", "[SaldoPosterior] >= 0");
        });

        builder.HasKey(t => t.Id);

        builder.Property(t => t.CuentaId)
            .IsRequired();

        builder.Property(t => t.Tipo)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(t => t.MontoRetirado)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(t => t.ComisionCobrada)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(t => t.MontoTotalDebitado)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(t => t.SaldoAnterior)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(t => t.SaldoPosterior)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(t => t.FechaUtc)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(t => t.ClaveIdempotencia)
            .IsRequired();

        builder.HasIndex(t => t.ClaveIdempotencia)
            .IsUnique()
            .HasDatabaseName("IX_Transacciones_ClaveIdempotencia");

        builder.HasOne<Cuenta>()
            .WithMany()
            .HasForeignKey(t => t.CuentaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
