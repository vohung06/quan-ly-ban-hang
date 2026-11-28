
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

public class TinhsController : Controller
{
    private readonly AppDbContext _context;

    public TinhsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: TINHS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Tinhs.ToListAsync());
    }

    // GET: TINHS/Details/5
    public async Task<IActionResult> Details(byte? matinh)
    {
        if (matinh == null)
        {
            return NotFound();
        }

        var tinh = await _context.Tinhs
            .FirstOrDefaultAsync(m => m.MaTinh == matinh);
        if (tinh == null)
        {
            return NotFound();
        }

        return View(tinh);
    }

    // GET: TINHS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TINHS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaTinh,TenTinh")] Tinh tinh)
    {
        if (ModelState.IsValid)
        {
            _context.Add(tinh);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(tinh);
    }

    // GET: TINHS/Edit/5
    public async Task<IActionResult> Edit(byte? matinh)
    {
        if (matinh == null)
        {
            return NotFound();
        }

        var tinh = await _context.Tinhs.FindAsync(matinh);
        if (tinh == null)
        {
            return NotFound();
        }
        return View(tinh);
    }

    // POST: TINHS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(byte? matinh, [Bind("MaTinh,TenTinh")] Tinh tinh)
    {
        if (matinh != tinh.MaTinh)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tinh);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TinhExists(tinh.MaTinh))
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
        return View(tinh);
    }

    // GET: TINHS/Delete/5
    public async Task<IActionResult> Delete(byte? matinh)
    {
        if (matinh == null)
        {
            return NotFound();
        }

        var tinh = await _context.Tinhs
            .FirstOrDefaultAsync(m => m.MaTinh == matinh);
        if (tinh == null)
        {
            return NotFound();
        }

        return View(tinh);
    }

    // POST: TINHS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(byte? matinh)
    {
        var tinh = await _context.Tinhs.FindAsync(matinh);
        if (tinh != null)
        {
            _context.Tinhs.Remove(tinh);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TinhExists(byte? matinh)
    {
        return _context.Tinhs.Any(e => e.MaTinh == matinh);
    }
}
