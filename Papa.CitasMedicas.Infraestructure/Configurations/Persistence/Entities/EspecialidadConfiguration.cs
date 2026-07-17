using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Papa.CitasMedicas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Entities
{
    public class EspecialidadConfiguration : EntidadBaseConfiguration<Especialidad>
    {
        public override void Configure(EntityTypeBuilder<Especialidad> builder)
        {
            base.Configure(builder);

            // Nombre de la tabla
            builder.ToTable("especialidad", schema: "citasmedicas");

            // Campos específicos
            builder.Property(e => e.Descripcion)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("descripcion");
        }
    }
}
