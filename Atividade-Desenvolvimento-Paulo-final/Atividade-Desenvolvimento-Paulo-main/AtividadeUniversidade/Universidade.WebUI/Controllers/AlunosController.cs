using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Universidade.Aplicacao.DTOs;
using Universidade.Aplicacao.Interfaces;

namespace Universidade.WebUI.Controllers
{
    public class AlunosController : Controller
    {
        private readonly IAlunoServico _alunoServico;
        public AlunosController(IAlunoServico alunoServico)
        {
            _alunoServico = alunoServico;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _alunoServico.ObterTodosAsync();
            return View(lista);
        }

        public IActionResult Criar() => View(new AlunoViewModel { DataMatricula = DateTime.UtcNow });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(AlunoViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            await _alunoServico.CriarAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(Guid id)
        {
            var vm = await _alunoServico.ObterPorIdAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(AlunoViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            await _alunoServico.AtualizarAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detalhes(Guid id)
        {
            var vm = await _alunoServico.ObterPorIdAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }

        public async Task<IActionResult> Deletar(Guid id)
        {
            var vm = await _alunoServico.ObterPorIdAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost, ActionName("Deletar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarDeletar(Guid id)
        {
            await _alunoServico.DeletarAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
