using Catalogo.Application.DTOs;
using Catalogo.Application.Interfaces;
using Catalogo.Domain.Entities;
using Catalogo.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json.Serialization;


namespace Catalogo.Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;
        public ItemService(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task<Guid> AdicionarItem(ItemDto itemDto)
        {
            var novoItem = new Item
            {
                Id = Guid.NewGuid(),
                Nome = itemDto.Nome,
                Descricao = itemDto.Descricao,
                Preco = itemDto.Preco,
                CategoriaId = itemDto.CategoriaId
            };

            await _itemRepository.Adicionar(novoItem);
            return novoItem.Id;
        }

        public async Task AtualizarItem(ItemDto itemDto)
        {
            var itemExistente = await _itemRepository.ObterPorId(itemDto.Id);

            if (itemExistente == null) throw new Exception("Item não encontrado");

            itemExistente.Nome = itemDto.Nome;
            itemExistente.Descricao = itemDto.Descricao;
            itemExistente.Preco = itemDto.Preco;

            await _itemRepository.Atualizar(itemExistente);
        }

        public async Task<IEnumerable<ItemDto>> ListarTodosItens()
        {
            var itens = await _itemRepository.ListarTodos(); 

            // Converte a lista de Entidades para lista de DTOs
            return itens.Select(i => new ItemDto
            {
                Id = i.Id,
                Nome = i.Nome,
                Descricao = i.Descricao,
                Preco = i.Preco,
                CategoriaId = i.CategoriaId
            });
        }

        public async Task<ItemDto> ObterPorId(Guid id)
        {
            var item = await _itemRepository.ObterPorId(id);
            if (item == null) return null;

            return new ItemDto
            {
                Id = item.Id,
                Nome = item.Nome,
                Descricao = item.Descricao,
            };
        }

        public async Task RemoverItem(Guid id)
        {
            await _itemRepository.Remover(id);
        }

        public async Task ImportarItensApi()
        {
            using (HttpClient httpClient = new HttpClient())
            {
                var resposta = await httpClient.GetAsync("https://6968f96569178471522c25ce.mockapi.io/item");

                if (resposta.IsSuccessStatusCode)
                {
                    var conteudo = await resposta.Content.ReadAsStringAsync();

                    var opcoes = new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        //aceita numeros vindo como string e converte para o tipo correto
                        NumberHandling = JsonNumberHandling.AllowReadingFromString
                    };
                    var itensApi = System.Text.Json.JsonSerializer.Deserialize<List<ItemExternoDto>>(conteudo, opcoes);

                    if(itensApi != null)
                    {
                        var categoriaPadraoId = Guid.Parse("11111111-1111-1111-1111-111111111111");

                        foreach (var ext in itensApi)
                        {
                            var novoitem = new Item
                            {
                                Id = Guid.NewGuid(),
                                Nome = ext.Nome,
                                Descricao = ext.Descricao,
                                Preco = ext.Preco,
                                CategoriaId = categoriaPadraoId
                            };

                            await _itemRepository.Adicionar(novoitem);
                        }
                    }
                }
            }
        }

        public async Task<ItemBuscaResultadoDto> BuscaAvancada(ItensFiltroDto filtro)
        {
            var query = _itemRepository.Consultar();

            if (!string.IsNullOrWhiteSpace(filtro.Nome))
                query = query.Where(query => query.Nome.Contains(filtro.Nome));

            if (filtro.PrecoMin.HasValue)
                query = query.Where(i => i.Preco >= filtro.PrecoMin.Value);

            if (filtro.PrecoMax.HasValue)
                query = query.Where(i => i.Preco <= filtro.PrecoMax.Value);

            if (filtro.CategoriaId.HasValue)
                query = query.Where(i => i.CategoriaId == filtro.CategoriaId.Value);

            //Agragaçao
            var totalItens = query.Count();
            var precoMedio = totalItens > 0 ? query.Average(i => i.Preco) : 0;

            //Ordenação
            query = filtro.OrdenarPor?.ToLower() switch
            {
                "nome" => filtro.Ascendente ? query.OrderBy(i => i.Nome) : query.OrderByDescending(i => i.Nome),
                "preco" => filtro.Ascendente ? query.OrderBy(i => i.Preco) : query.OrderByDescending(i => i.Preco),
                _ => query.OrderBy(i => i.Id) 
            };

            //Paginação
            var itensPaginados = await query
                .Skip((filtro.Pagina - 1) * filtro.ItensPorPagina)
                .Take(filtro.ItensPorPagina)
                .ToListAsync();

            //Mapeamento para DTO e Retorno
            return new ItemBuscaResultadoDto
            {
                TotalItens = totalItens,
                PrecoMedio = precoMedio,
                Itens = itensPaginados.Select(i => new ItemDto
                {
                    Id = i.Id,
                    Nome = i.Nome,
                    Preco = i.Preco,
                    Descricao = i.Descricao,
                    CategoriaId = i.CategoriaId
                })
            };

        }

        public async Task<byte[]> GerarRelatorioCsv()
        {
            var itens = await _itemRepository.ListarTodos();

            //concatenar os textos
            var csv = new StringBuilder();

            csv.AppendLine("Id;Nome;Descricao;Preco");

            foreach(var item in itens)
            {
                csv.AppendLine($"{item.Id};{item.Nome};{item.Descricao};{item.Preco}");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public void Dispose()
        {
            _itemRepository?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
