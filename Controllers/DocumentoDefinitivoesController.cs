using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NDD.Data;
using NDD.Models;

namespace NDD.Controllers
{
    public class DocumentoDefinitivoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DocumentoDefinitivoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DocumentoDefinitivoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.DocumentoDefinitivoes.ToListAsync());
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentoDefinitivoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoDefinitivo = await _context.DocumentoDefinitivoes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentoDefinitivo == null)
            {
                return NotFound();
            }

            return View(documentoDefinitivo);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentoDefinitivoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DocumentoDefinitivoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DataCriacao,DataUpload,NomeArquivo,CaminhoArquivo,Tipo,Responsavel,TempoArmazenamento")] DocumentoDefinitivo documentoDefinitivo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(documentoDefinitivo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documentoDefinitivo);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentoDefinitivoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoDefinitivo = await _context.DocumentoDefinitivoes.FindAsync(id);
            if (documentoDefinitivo == null)
            {
                return NotFound();
            }
            return View(documentoDefinitivo);
        }

        // POST: DocumentoDefinitivoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DataCriacao,DataUpload,NomeArquivo,CaminhoArquivo,Tipo,Responsavel,TempoArmazenamento")] DocumentoDefinitivo documentoDefinitivo)
        {
            if (id != documentoDefinitivo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(documentoDefinitivo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentoDefinitivoExists(documentoDefinitivo.Id))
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
            return View(documentoDefinitivo);
        }

        // GET: DocumentoDefinitivoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoDefinitivo = await _context.DocumentoDefinitivoes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentoDefinitivo == null)
            {
                return NotFound();
            }

            return View(documentoDefinitivo);
        }

        // POST: DocumentoDefinitivoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var documentoDefinitivo = await _context.DocumentoDefinitivoes.FindAsync(id);
            if (documentoDefinitivo != null)
            {
                _context.DocumentoDefinitivoes.Remove(documentoDefinitivo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DocumentoDefinitivoExists(int id)
        {
            return _context.DocumentoDefinitivoes.Any(e => e.Id == id);
        }
    }
}
