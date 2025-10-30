using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Universidade.Aplicacao.Interfaces
{
    public interface IRepositorio<T> where T : class
    {
        Task<T> ObterPorIdAsync(Guid id);
        Task<IEnumerable<T>> ObterTodosAsync();
        Task AdicionarAsync(T entidade);
        void Atualizar(T entidade);
        void Remover(T entidade);
    }
}
