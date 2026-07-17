using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Entities
{
    public class EntidadBaseConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : EntidadBase
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.Estado).IsRequired().HasColumnName("estado");
            builder.Property(e => e.FechaCreacion).IsRequired().HasColumnName("fecha_creacion");
            builder.Property(e => e.UsuarioCreacion).IsRequired().HasColumnName("usuario_creacion");
            builder.Property(e => e.FechaActualizacion).IsRequired(false).HasColumnName("fecha_actualizacion");
            builder.Property(e => e.UsuarioActualizacion).IsRequired(false).HasColumnName("usuario_actualizacion");
        }
    }
}
