using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Universidade.Aplicacao.DTOs;
using Universidade.Aplicacao.Interfaces;
using Universidade.Dominio.Entidades;
using Universidade.Infraestrutura.Data;

namespace Universidade.Aplicacao.Servicos
{
    public class AlunoServico : IAlunoServico
    {
        private readonly IRepositorio<Aluno> _repositorioAluno;
        private readonly IUnidadeTrabalho _unidadeTrabalho;

        public AlunoServico(IRepositorio<Aluno> repositorioAluno, IUnidadeTrabalho unidadeTrabalho)
        {
            _repositorioAluno = repositorioAluno;
            _unidadeTrabalho = unidadeTrabalho;
        }

        public async Task<AlunoViewModel> CriarAsync(AlunoViewModel vm)
        {
            var entidade = new Aluno(vm.NomeCompleto, vm.Email, vm.DataMatricula);
            await _repositorioAluno.AdicionarAsync(entidade);
            await _unidadeTrabalho.CommitAsync();
            vm.Id = entidade.Id;
            return vm;
        }

        public async Task DeletarAsync(Guid id)
        {
            var e = await _repositorioAluno.ObterPorIdAsync(id);
            if (e == null) throw new KeyNotFoundException("Aluno não encontrado");
            _repositorioAluno.Remover(e);
            await _unidadeTrabalho.CommitAsync();
        }

        public async Task<IEnumerable<AlunoViewModel>> ObterTodosAsync()
        {
            var lista = await _repositorioAluno.ObterTodosAsync();
            return lista.Select(a => new AlunoViewModel {
                Id = a.Id,
                NomeCompleto = a.NomeCompleto,
                Email = a.Email,
                DataMatricula = a.DataMatricula
            });
        }

        public async Task<AlunoViewModel> ObterPorIdAsync(Guid id)
        {
            var a = await _repositorioAluno.ObterPorIdAsync(id);
            if (a == null) return null;
            return new AlunoViewModel {
                Id = a.Id,
                NomeCompleto = a.NomeCompleto,
                Email = a.Email,
                DataMatricula = a.DataMatricula
            };
        }

        public async Task AtualizarAsync(AlunoViewModel vm)
        {
            var a = await _repositorioAluno.ObterPorIdAsync(vm.Id);
            if (a == null) throw new KeyNotFoundException("Aluno não encontrado");
            a.Atualizar(vm.NomeCompleto, vm.Email);
            _repositorioAluno.Atualizar(a);
            await _unidadeTrabalho.CommitAsync();
        }
    }
}
