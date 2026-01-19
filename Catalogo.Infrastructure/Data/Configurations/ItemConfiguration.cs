using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo.Infrastructure.Data.Configurations
{
    public class ItemConfiguration : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.ToTable("Itens");
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Nome).IsRequired().HasMaxLength(150);
            builder.Property(i => i.Preco).HasPrecision(18, 2); // Regra para dinheiro

            // Seed de Itens
            builder.HasData(
                new Item
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Nome = "Smartphone",
                    Descricao = "Android 14",
                    Preco = 2500,
                    CategoriaId = Guid.Parse("11111111-1111-1111-1111-111111111111")
                },
                new Item
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Nome = "Cadeira Gamer",
                    Descricao = "Ergonômica",
                    Preco = 1200,
                    CategoriaId = Guid.Parse("22222222-2222-2222-2222-222222222222")
                },
                new Item
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Nome = "Mesa gamer",
                    Descricao = "Mesa para pc",
                    Preco = 200,
                    CategoriaId = Guid.Parse("22222222-2222-2222-2222-222222222222")
                },
                new Item
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Nome = "Mouse sem fio",
                    Descricao = "Mouse Bluetooth",
                    Preco = 150,
                    CategoriaId = Guid.Parse("11111111-1111-1111-1111-111111111111")
                },
                new Item
                {
                    Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    Nome = "Monitor",
                    Descricao = "Monitor 27 polegadas",
                    Preco = 1050,
                    CategoriaId = Guid.Parse("11111111-1111-1111-1111-111111111111")
                }
            );
        }
    }
}
