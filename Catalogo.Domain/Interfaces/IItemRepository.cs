using Catalogo.Domain.Entities;

namespace Catalogo.Domain.Interfaces
{
    public interface IItemRepository : IRepository<Item>
    {
        Task<IEnumerable<Item>> ObterPorCategoria(Guid categoriaId);
    }
}
