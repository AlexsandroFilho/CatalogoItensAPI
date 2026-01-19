using Catalogo.Domain.Entities;
using Catalogo.Domain.Interfaces;
using Catalogo.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo.Infrastructure.Repositories
{
    public class ItemRepository : Repository<Item>, IItemRepository
    {
        public ItemRepository(CatalogoDbContext context) : base(context)
        {
        }

        public Task<IEnumerable<Item>> ObterPorCategoria(Guid categoriaId)
        {
            throw new NotImplementedException();
        }
    }
}
