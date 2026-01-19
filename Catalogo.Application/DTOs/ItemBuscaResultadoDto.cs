

namespace Catalogo.Application.DTOs
{
    public record ItemBuscaResultadoDto
    {
        public IEnumerable<ItemDto> Itens { get; set; }
        public int TotalItens { get; set; }
        public decimal PrecoMedio { get; set; }
    }
}
