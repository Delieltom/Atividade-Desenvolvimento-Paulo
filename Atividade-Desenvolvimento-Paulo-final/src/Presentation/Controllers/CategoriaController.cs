using Application.DTOs;
using Application.Mapping;
using Application.ViewModels;
using Domain.Entities;
using Infrastructure.Repositories;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ICategoriaRepository _repo;

        public CategoriaController(ICategoriaRepository repo)
        {
            _repo = repo;
            MapsterConfig.RegisterMappings();
        }

        public async Task<IActionResult> Index()
        {
            var items = await _repo.GetAllAsync();
            var vm = items.Adapt<System.Collections.Generic.List<CategoriaDto>>();
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            var items = await _repo.GetAllAsync(q);
            var vm = items.Adapt<System.Collections.Generic.List<CategoriaDto>>();
            return PartialView("_CategoriasListPartial", vm);
        }

        public IActionResult Create() => View(new CategoriaViewModel());

        [HttpPost]
        public async Task<IActionResult> Create(CategoriaViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var entity = model.Adapt<Categoria>();
            await _repo.AddAsync(entity);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            var vm = item.Adapt<CategoriaViewModel>();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CategoriaViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var entity = model.Adapt<Categoria>();
            await _repo.UpdateAsync(entity);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
