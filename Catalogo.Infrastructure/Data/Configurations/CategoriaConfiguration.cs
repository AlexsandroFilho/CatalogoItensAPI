using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo.Infrastructure.Data.Configurations
{
    public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.ToTable("Categorias"); // Nome da tabela
            builder.HasKey(c => c.Id);     // Chave primária

            builder.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(100);

            // Seed de Categorias
            builder.HasData(
                new Categoria { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Nome = "Eletrônicos" },
                new Categoria { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Nome = "Móveis" }
            );
        }
    }
}
