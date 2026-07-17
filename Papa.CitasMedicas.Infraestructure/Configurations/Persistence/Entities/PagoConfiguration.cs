using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Papa.CitasMedicas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Entities
{
    public class PagoConfiguration : EntidadBaseConfiguration<Pago>
    {
        public override void Configure(EntityTypeBuilder<Pago> builder)
        {
            base.Configure(builder);

            // Nombre de la tabla
            builder.ToTable("pago", schema: "citasmedicas");

            // Campos específicos
            builder.Property(p => p.CitaId)
                .IsRequired()
                .HasColumnName("cita_id");

            builder.Property(p => p.FechaPago)
                .IsRequired()
                .HasColumnName("fecha_pago");

            builder.Property(p => p.Confirmado)
                .IsRequired()
                .HasColumnName("confirmado");

            // Objeto de Valor: Importe (Monto)
            builder.OwnsOne(p => p.Monto, m =>
            {
                m.Property(x => x.Moneda)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("monto_moneda");

                m.Property(x => x.Monto)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasColumnName("monto_valor");
            });

            // Índices
            builder.HasIndex(p => p.CitaId);
        }
    }
}
