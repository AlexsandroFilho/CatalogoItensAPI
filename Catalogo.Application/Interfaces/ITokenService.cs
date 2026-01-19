using Catalogo.Domain.Entities;

namespace Catalogo.Application.Interfaces
{
    public interface ITokenService
    {
        Task<string> GerarToken(Usuario usuario);
    }
}
