using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Universidade.Aplicacao.DTOs;

namespace Universidade.Aplicacao.Interfaces
{
    public interface IAlunoServico
    {
        Task<IEnumerable<AlunoViewModel>> ObterTodosAsync();
        Task<AlunoViewModel> ObterPorIdAsync(Guid id);
        Task<AlunoViewModel> CriarAsync(AlunoViewModel vm);
        Task AtualizarAsync(AlunoViewModel vm);
        Task DeletarAsync(Guid id);
    }
}
