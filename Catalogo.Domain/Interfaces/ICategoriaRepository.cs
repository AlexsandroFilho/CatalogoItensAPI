using Catalogo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo.Domain.Interfaces
{
    public interface ICategoriaRepository : IRepository<Categoria>
    {
        Task<Categoria> ObterCategoriaComItens(Guid categoriaId);
    }
}
