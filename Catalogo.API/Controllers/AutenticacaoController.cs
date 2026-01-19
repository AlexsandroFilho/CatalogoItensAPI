using Catalogo.Application.DTOs;
using Catalogo.Application.Interfaces;
using Catalogo.Application.Services;
using Catalogo.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Catalogo.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AutenticacaoController : ControllerBase
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IAuditService _auditService;


        public AutenticacaoController(UserManager<Usuario> userManager, ITokenService tokenService, IAuditService auditService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _auditService = auditService;
        }

        [HttpPost("registar")]
        public async Task<IActionResult> Registrar(RegistroDto dto)
        {

            var usuario = new Usuario
            {
                UserName = dto.Email,
                Email = dto.Email,
                Nome = dto.Nome
            };

            var resultado = await _userManager.CreateAsync(usuario, dto.Senha);

            if (!resultado.Succeeded)
                return BadRequest(resultado.Errors);

            //Atribui a Role (Se não vier no DTO, assume "Viewer")
            var role = string.IsNullOrWhiteSpace(dto.Role) ? "Viewer" : dto.Role;
            await _userManager.AddToRoleAsync(usuario, role);

            return Ok(new { mensagem = "Usuário registrado com sucesso!" });
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var usuario = await _userManager.FindByEmailAsync(dto.Email);
            var senha = await _userManager.CheckPasswordAsync(usuario, dto.Senha);

            if(usuario != null && senha)
            {
                var token = await _tokenService.GerarToken(usuario);

                await _auditService.RegistrarLog(
                action: "Login bem-sucedido",
                userId: dto.Email,
                payload: $"Usuário {dto.Email} acessou o sistema."
                );

                return Ok(new { token });
            }

            return Unauthorized("E-mail ou senha inválidos.");
        }

       
    }
}
