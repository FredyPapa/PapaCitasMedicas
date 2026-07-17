using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Papa.CitasMedicas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Entities
{
    public class PacienteConfiguration : EntidadBaseConfiguration<Paciente>
    {
        public override void Configure(EntityTypeBuilder<Paciente> builder)
        {
            base.Configure(builder);

            // Nombre de la tabla
            builder.ToTable("paciente", schema: "citasmedicas");

            // Campos específicos
            builder.Property(p => p.ApellidoPaterno)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("apellido_paterno");

            builder.Property(p => p.ApellidoMaterno)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("apellido_materno");

            builder.Property(p => p.Nombres)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnName("nombres");

            builder.Property(p => p.Correo)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnName("correo");

            // Objeto de Valor: DocumentoIdentidad
            builder.OwnsOne(p => p.DocumentoIdentidad, di =>
            {
                di.Property(d => d.Tipo)
                    .IsRequired()
                    .HasMaxLength(12)
                    .HasColumnName("tipo_documento");

                di.Property(d => d.Numero)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnName("numero_documento");

                di.HasIndex(d => new { d.Tipo, d.Numero }).IsUnique();
            });

            // Objeto de Valor: NumeroCelular
            builder.OwnsOne(p => p.NumeroCelular, nc =>
            {
                nc.Property(c => c.CodigoPais)
                    .IsRequired()
                    .HasMaxLength(5)
                    .HasColumnName("celular_codigo_pais");

                nc.Property(c => c.Numero)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnName("celular_numero");

                nc.HasIndex(c => new { c.CodigoPais, c.Numero });
            });

            // Relaciones
            builder.HasMany(p => p.Citas)
                .WithOne(c => c.Paciente)
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        }
    }
}

