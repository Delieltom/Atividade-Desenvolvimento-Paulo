using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _ctx;
        public CategoriaRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Categoria categoria)
        {
            await _ctx.Categorias.AddAsync(categoria);
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var cat = await _ctx.Categorias.FindAsync(id);
            if (cat == null) return;
            _ctx.Categorias.Remove(cat);
            await _ctx.SaveChangesAsync();
        }

        public async Task<IEnumerable<Categoria>> GetAllAsync(string filtro = null)
        {
            var q = _ctx.Categorias.Include(c => c.Produtos).AsQueryable();
            if (!string.IsNullOrWhiteSpace(filtro))
                q = q.Where(c => c.Nome.Contains(filtro) || c.Descricao.Contains(filtro));
            return await q.OrderBy(c => c.Nome).ToListAsync();
        }

        public async Task<Categoria> GetByIdAsync(Guid id)
        {
            return await _ctx.Categorias.Include(c => c.Produtos).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateAsync(Categoria categoria)
        {
            _ctx.Categorias.Update(categoria);
            await _ctx.SaveChangesAsync();
        }
    }
}
