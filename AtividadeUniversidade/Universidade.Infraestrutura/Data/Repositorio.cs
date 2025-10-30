using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Universidade.Aplicacao.Interfaces;

namespace Universidade.Infraestrutura.Data
{
    public class Repositorio<T> : IRepositorio<T> where T : class
    {
        protected readonly AppDbContext _context;
        public Repositorio(AppDbContext context) => _context = context;

        public async Task AdicionarAsync(T entidade) => await _context.Set<T>().AddAsync(entidade);

        public async Task<IEnumerable<T>> ObterTodosAsync() => await _context.Set<T>().ToListAsync();

        public async Task<T> ObterPorIdAsync(Guid id) => await _context.Set<T>().FindAsync(id);

        public void Remover(T entidade) => _context.Set<T>().Remove(entidade);

        public void Atualizar(T entidade) => _context.Set<T>().Update(entidade);
    }
}
