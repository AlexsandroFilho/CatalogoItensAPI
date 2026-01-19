using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo.Domain.Entities
{
    public class Categoria
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public bool Ativo { get; set; }

        // Relacionamento: Uma categoria tem muitos itens
        public ICollection<Item> Itens { get; set; }
    }
}
