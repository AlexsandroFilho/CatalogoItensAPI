using Catalogo.Application.DTOs;


namespace Catalogo.Application.Interfaces
{
    public interface IItemService : IDisposable
    {
        Task<Guid> AdicionarItem(ItemDto itemDto);
        Task<ItemDto> ObterPorId(Guid id);
        Task<IEnumerable<ItemDto>> ListarTodosItens();
        Task AtualizarItem(ItemDto itemDto);
        Task RemoverItem(Guid id);
        Task<ItemBuscaResultadoDto> BuscaAvancada(ItensFiltroDto filtro);
        Task ImportarItensApi();
        Task<byte[]> GerarRelatorioCsv();
    }
}
