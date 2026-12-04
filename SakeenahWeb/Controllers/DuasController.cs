
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SakeenahWeb.Models;
using SakeenahWeb.Data;

public class DuasController : Controller
{
    private readonly ApplicationDbContext _context;

    public DuasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: DUAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Dua.ToListAsync());
    }

    // GET: DUAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dua = await _context.Dua
            .FirstOrDefaultAsync(m => m.Id == id);
        if (dua == null)
        {
            return NotFound();
        }

        return View(dua);
    }

    // GET: DUAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DUAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Emotion,ArabicText,Source")] Dua dua)
    {
        if (ModelState.IsValid)
        {
            _context.Add(dua);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(dua);
    }

    // GET: DUAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dua = await _context.Dua.FindAsync(id);
        if (dua == null)
        {
            return NotFound();
        }
        return View(dua);
    }

    // POST: DUAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Emotion,ArabicText,Source")] Dua dua)
    {
        if (id != dua.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(dua);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DuaExists(dua.Id))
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
        return View(dua);
    }

    // GET: DUAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var dua = await _context.Dua
            .FirstOrDefaultAsync(m => m.Id == id);
        if (dua == null)
        {
            return NotFound();
        }

        return View(dua);
    }

    // POST: DUAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var dua = await _context.Dua.FindAsync(id);
        if (dua != null)
        {
            _context.Dua.Remove(dua);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DuaExists(int? id)
    {
        return _context.Dua.Any(e => e.Id == id);
    }
}
