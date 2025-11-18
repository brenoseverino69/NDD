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
    public class DocumentoTemporariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DocumentoTemporariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DocumentoTemporarios
        public async Task<IActionResult> Index()
        {
            return View(await _context.DocumentoTemporarios.ToListAsync());
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentoTemporarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoTemporario = await _context.DocumentoTemporarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentoTemporario == null)
            {
                return NotFound();
            }

            return View(documentoTemporario);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentoTemporarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DocumentoTemporarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DataCriacao,DataUpload,NomeArquivo,CaminhoArquivo,Tipo,Responsavel")] DocumentoTemporario documentoTemporario)
        {
            if (ModelState.IsValid)
            {
                _context.Add(documentoTemporario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documentoTemporario);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentoTemporarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoTemporario = await _context.DocumentoTemporarios.FindAsync(id);
            if (documentoTemporario == null)
            {
                return NotFound();
            }
            return View(documentoTemporario);
        }
        [Authorize(Roles = "Admin")]
        // POST: DocumentoTemporarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DataCriacao,DataUpload,NomeArquivo,CaminhoArquivo,Tipo,Responsavel")] DocumentoTemporario documentoTemporario)
        {
            if (id != documentoTemporario.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(documentoTemporario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentoTemporarioExists(documentoTemporario.Id))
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
            return View(documentoTemporario);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentoTemporarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentoTemporario = await _context.DocumentoTemporarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentoTemporario == null)
            {
                return NotFound();
            }

            return View(documentoTemporario);
        }
        
        // POST: DocumentoTemporarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var documentoTemporario = await _context.DocumentoTemporarios.FindAsync(id);
            if (documentoTemporario != null)
            {
                _context.DocumentoTemporarios.Remove(documentoTemporario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DocumentoTemporarioExists(int id)
        {
            return _context.DocumentoTemporarios.Any(e => e.Id == id);
        }
    }
}
