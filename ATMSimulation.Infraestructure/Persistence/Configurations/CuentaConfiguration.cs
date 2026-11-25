using ATMSimulation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATMSimulation.Infraestructure.Persistence.Configurations;

public sealed class CuentaConfiguration : IEntityTypeConfiguration<Cuenta>
{
    public void Configure(EntityTypeBuilder<Cuenta> builder)
    {
        builder.ToTable("Cuentas", table =>
        {
            table.HasCheckConstraint("CK_Cuentas_SaldoActual_NoNegativo", "[SaldoActual] >= 0");
        });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.NumeroCuenta)
            .HasColumnType("varchar(20)")
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(c => c.NumeroCuenta)
            .IsUnique()
            .HasDatabaseName("IX_Cuentas_NumeroCuenta");

        builder.Property(c => c.NombreTitular)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(c => c.SaldoActual)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(c => c.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();
    }
}
