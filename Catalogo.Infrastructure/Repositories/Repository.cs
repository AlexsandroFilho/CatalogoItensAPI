using Catalogo.Domain.Interfaces;
using Catalogo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly CatalogoDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(CatalogoDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task Adicionar(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync(); 
        }

        public async Task<T?> ObterPorId(Guid id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> ListarTodos()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public async Task Atualizar(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Remover(Guid id)
        {
            var entity = await ObterPorId(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public IQueryable<T> Consultar()
        {
            return _dbSet.AsNoTracking().AsQueryable();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
