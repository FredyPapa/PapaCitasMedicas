using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Papa.CitasMedicas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Entities
{
    public class HorarioAtencionConfiguration : EntidadBaseConfiguration<HorarioAtencion>
    {
        public override void Configure(EntityTypeBuilder<HorarioAtencion> builder)
        {
            base.Configure(builder);

            // Nombre de la tabla
            builder.ToTable("horario_atencion", schema: "citasmedicas");

            // Campos específicos
            builder.Property(h => h.MedicoId)
                .IsRequired()
                .HasColumnName("medico_id");

            builder.Property(h => h.EstaDisponible)
                .IsRequired()
                .HasColumnName("esta_disponible");

            // Objeto de Valor: RangoTiempo
            builder.OwnsOne(h => h.Rango, r =>
            {
                r.Property(x => x.Inicio)
                    .IsRequired()
                    .HasColumnName("fecha_inicio");

                r.Property(x => x.Fin)
                    .IsRequired()
                    .HasColumnName("fecha_fin");
            });

            // Índices
            builder.HasIndex(h => h.MedicoId);

            // Relaciones
            builder.HasOne(h => h.Medico)
                .WithMany(m => m.HorariosAtencion)
                .HasForeignKey(h => h.MedicoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(h => h.Medico).AutoInclude();
        }
    }
}
