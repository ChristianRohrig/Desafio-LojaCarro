using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LojaCarro.Data;
using LojaCarro.Models;
using LojaCarro.Models.ViewModels;

namespace LojaCarro.Controllers
{
    public class NotasController : Controller
    {
        private readonly LojaCarroContext _context;

        public NotasController(LojaCarroContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Nota> listaNotas = await _context.Nota.Include("Cliente").Include("Vendedor").Include("Carro").ToListAsync();
            
            return View(listaNotas);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nota = await _context.Nota
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nota == null)
            {
                return NotFound();
            }

            return View(nota);
        }

        public IActionResult Create()
        {
            var viewModel = new NotaFormViewModel();
            viewModel.Nota = new Nota();
            viewModel.Carro = _context.Carro.ToList();
            viewModel.Vendedor = _context.Vendedor.ToList();
            viewModel.Cliente = _context.Cliente.ToList();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Nota nota)
        {
            Carro carro = _context.Carro.FirstOrDefault(c => c.Id == nota.IdCarro);
            if(carro == null)
            {
                return NotFound("Carro não encontrado.");
            }
            nota.ValorVenda = Convert.ToDecimal(carro.Preco);
            nota.DataEmissao = DateTime.Now;
            nota.Garantia = nota.DataEmissao.AddYears(1);
            _context.Add(nota);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nota = await _context.Nota.FindAsync(id);
            if (nota == null)
            {
                return NotFound();
            }
            return View(nota);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Numero,DataEmissao,Garantia,ValorVenda,IdComprador,IdVendedor,IdCarro")] Nota nota)
        {
            if (id != nota.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nota);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NotaExists(nota.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(nota);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nota = await _context.Nota
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nota == null)
            {
                return NotFound();
            }

            return View(nota);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nota = await _context.Nota.FindAsync(id);
            if (nota != null)
            {
                _context.Nota.Remove(nota);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NotaExists(int id)
        {
            return _context.Nota.Any(e => e.Id == id);
        }
    }
}
