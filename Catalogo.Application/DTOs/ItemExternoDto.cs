using System.Text.Json.Serialization;

namespace Catalogo.Application.DTOs
{
    public record ItemExternoDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("nome")]
        public string Nome { get; set; }

        [JsonPropertyName("descricao")]
        public string Descricao { get; set; }

        [JsonPropertyName("preco")]
        public decimal Preco { get; set; }
    }
}
