using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo.Domain.Interfaces
{
    public interface IRepository<T> : IDisposable where T : class
    {
        Task Adicionar(T entity);
        Task<T> ObterPorId(Guid id);
        Task<IEnumerable<T>> ListarTodos();
        Task Atualizar(T entity);
        Task Remover(Guid id);

        // Para consulta com LINQ
        IQueryable<T> Consultar();
    }
}
