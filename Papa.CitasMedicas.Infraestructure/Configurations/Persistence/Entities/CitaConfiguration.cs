using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Entities
{
    public class CitaConfiguration : EntidadBaseConfiguration<Cita>
    {
        public override void Configure(EntityTypeBuilder<Cita> builder)
        {
            base.Configure(builder);

            // Nombre de la tabla
            builder.ToTable("cita", schema: "citasmedicas");

            // Campos específicos
            builder.Property(c => c.PacienteId)
                .IsRequired()
                .HasColumnName("paciente_id");

            builder.Property(c => c.MedicoId)
                .IsRequired()
                .HasColumnName("medico_id");

            builder.Property(c => c.EstadoCita)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasColumnName("estado_cita");

            builder.Property(c => c.Costo)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasColumnName("costo");

            // Objeto de Valor: RangoTiempo (Horario)
            builder.OwnsOne(c => c.Horario, h =>
            {
                h.Property(x => x.Inicio)
                    .IsRequired()
                    .HasColumnName("fecha_inicio");

                h.Property(x => x.Fin)
                    .IsRequired()
                    .HasColumnName("fecha_fin");
            });

            // Índices
            builder.HasIndex(c => c.PacienteId);
            builder.HasIndex(c => c.MedicoId);

            // Relaciones
            builder.HasOne(c => c.Paciente)
                .WithMany(p => p.Citas)
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Medico)
                .WithMany(m => m.Citas)
                .HasForeignKey(c => c.MedicoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Pagos)
                .WithOne(p => p.Cita)
                .HasForeignKey(p => p.CitaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(c => c.Paciente).AutoInclude();
            builder.Navigation(c => c.Medico).AutoInclude();
        }
    }
}
