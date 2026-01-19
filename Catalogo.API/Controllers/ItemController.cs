using Catalogo.Application.DTOs;
using Catalogo.Application.Interfaces;
using Catalogo.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catalogo.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ItemController : ControllerBase
    {

        private readonly IItemService _itemService;
        private readonly IAuditService _auditService;

        public ItemController(IItemService itemService, IAuditService auditService)
        {
            _itemService = itemService;
            _auditService = auditService;
        }

        [HttpPost]
        [Authorize(Roles = "Editor,Admin")]
        public async Task<IActionResult> AdicionarItem(ItemDto itemDto)
        {
            if (itemDto == null) 
                return BadRequest("ItemDto não pode ser nulo.");

            Guid novoId = await _itemService.AdicionarItem(itemDto);

            await _auditService.RegistrarLog(
                action: "Criação de Item",
                userId: User.Identity.Name ?? "Sistema",
                payload: $"Item {itemDto.Nome} criado com o ID: {novoId}."
            );

            return Ok(new { mensagem = "Item adicionado com sucesso.", id = novoId });
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Viewer,Editor,Admin")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var item = await _itemService.ObterPorId(id);
            if (item == null)
                return NotFound("Item não encontrado.");
            return Ok(item);
        }

        [HttpGet]
        [Authorize(Roles = "Viewer,Editor,Admin")]
        public async Task<IActionResult> ListarTodosItens()
        {
            var itens = await _itemService.ListarTodosItens();
            return Ok(itens);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Editor,Admin")]
        public async Task<IActionResult> AtualizarItem(ItemDto itemDto)
        {
            var itemExistente = await _itemService.ObterPorId(itemDto.Id);
            if (itemExistente == null)
                return NotFound("Item não encontrado.");

            await _itemService.AtualizarItem(itemDto);

            await _auditService.RegistrarLog(
            action: "Atualização de Item",
            userId: User.Identity.Name ?? "Sistema",
            payload: $"Item {itemDto.Nome}, ID: {itemDto.Id}."
            );

            return Ok("Item atualizado com sucesso.");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoverItem(Guid id)
        {
            var itemExistente = await _itemService.ObterPorId(id);
            if (itemExistente == null)
                return NotFound("Item não encontrado.");
            await _itemService.RemoverItem(id);

            await _auditService.RegistrarLog(
            action: "Exclusão de Item",
            userId: User.Identity.Name ?? "Sistema",
            payload: $"Item ID: {id}"
            );

            return Ok("Item removido com sucesso.");
        }

        [HttpPost("importar")]
        [Authorize(Roles = "Editor,Admin")]
        public async Task<IActionResult> ImportarItensApi()
        {
            try
            {
                await _itemService.ImportarItensApi();

                await _auditService.RegistrarLog(
                action: "Importação de itens via API",
                userId: User.Identity.Name ?? "Sistema",
                payload: $"Ites vindo de API externa."
                );

                return Ok("Dados importados da API externa e persistidos com sucesso!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao importar dados: {ex.Message}");
            }

        }

        [HttpGet("busca-avancada")]
        [Authorize(Roles = "Viewer,Editor,Admin")]
        public async Task<IActionResult> BuscaAvancada([FromQuery] ItensFiltroDto filtro)
        {
            var resultado = await _itemService.BuscaAvancada(filtro);

            await _auditService.RegistrarLog(
            action: "Busca avançada",
            userId: User.Identity.Name ?? "Sistema",
            payload: $"Busca com o filtro: {filtro}"
            );

            return Ok(resultado);
        }

        [HttpGet("exportar-relatorio")]
        [Authorize(Roles = "Viewer,Editor,Admin")]
        public async Task<IActionResult> GerarRelatorioItens()
        {
            byte[] dadosDoArquivo = await _itemService.GerarRelatorioCsv();

            await _auditService.RegistrarLog(
            action: "Exportação de arquivo csv",
            userId: User.Identity.Name ?? "Sistema",
            payload: $"Criação de tabela .csv de itens"
            );

            return File(dadosDoArquivo, "text/csv", "catalogo-de-itens.csv");
        }
    }
}
