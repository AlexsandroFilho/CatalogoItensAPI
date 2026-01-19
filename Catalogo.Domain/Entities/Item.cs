using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo.Domain.Entities
{
    public class Item
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public DateTime DataCriacao { get; set; }

        // Chave Estrangeira
        public Guid CategoriaId { get; set; }
        public Categoria Categoria { get; set; }
    }
}
