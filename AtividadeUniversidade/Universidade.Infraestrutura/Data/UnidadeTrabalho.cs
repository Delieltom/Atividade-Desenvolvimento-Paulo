using System.Threading.Tasks;

namespace Universidade.Infraestrutura.Data
{
    public interface IUnidadeTrabalho
    {
        Task CommitAsync();
    }

    public class UnidadeTrabalho : IUnidadeTrabalho
    {
        private readonly AppDbContext _context;
        public UnidadeTrabalho(AppDbContext context) => _context = context;
        public async Task CommitAsync() => await _context.SaveChangesAsync();
    }
}
