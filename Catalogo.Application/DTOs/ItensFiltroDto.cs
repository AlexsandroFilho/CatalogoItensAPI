

namespace Catalogo.Application.DTOs
{
    public record ItensFiltroDto
    {
        public string? Nome { get; set; }
        public decimal? PrecoMin { get; set; }
        public decimal? PrecoMax { get; set; }
        public Guid? CategoriaId { get; set; }

        // Ordenação e Paginação
        public string? OrdenarPor { get; set; }
        public bool Ascendente { get; set; } = true;
        public int Pagina { get; set; } = 1;
        public int ItensPorPagina { get; set; } = 10;
    }
}
