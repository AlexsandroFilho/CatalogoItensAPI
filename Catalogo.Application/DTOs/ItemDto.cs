

namespace Catalogo.Application.DTOs
{
    public record ItemDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public Guid CategoriaId { get; set; }
    }
}
