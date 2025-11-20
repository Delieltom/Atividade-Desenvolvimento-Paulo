using Universidade.Aplicacao.Interfaces;

namespace Universidade.Infraestrutura.Data
{
    public interface IFabricaRepositorio
    {
        IRepositorio<T> CriarRepositorio<T>() where T : class;
    }

    public class FabricaRepositorio : IFabricaRepositorio
    {
        private readonly AppDbContext _context;
        public FabricaRepositorio(AppDbContext context) => _context = context;

        public IRepositorio<T> CriarRepositorio<T>() where T : class
        {
            return new Repositorio<T>(_context);
        }
    }
}
