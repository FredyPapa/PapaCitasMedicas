using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Papa.CitasMedicas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Entities
{
    public class MedicoConfiguration : EntidadBaseConfiguration<Medico>
    {
        public override void Configure(EntityTypeBuilder<Medico> builder)
        {
            base.Configure(builder);

            // Nombre de la tabla
            builder.ToTable("medico", schema: "citasmedicas");

            // Campos específicos
            builder.Property(m => m.ApellidoPaterno)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("apellido_paterno");

            builder.Property(m => m.ApellidoMaterno)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("apellido_materno");

            builder.Property(m => m.Nombres)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnName("nombres");

            builder.Property(m => m.EspecialidadId)
                .IsRequired()
                .HasColumnName("especialidad_id");

            // Objeto de Valor: DocumentoIdentidad
            builder.OwnsOne(m => m.DocumentoIdentidad, di =>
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

            // Índices
            builder.HasIndex(m => m.EspecialidadId);

            // Relaciones
            builder.HasOne(m => m.Especialidad)
                .WithMany(e => e.Medicos)
                .HasForeignKey(m => m.EspecialidadId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(m => m.Especialidad).AutoInclude();

            builder.HasMany(m => m.HorariosAtencion)
                .WithOne(h => h.Medico)
                .HasForeignKey(h => h.MedicoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(m => m.Citas)
                .WithOne(c => c.Medico)
                .HasForeignKey(c => c.MedicoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
