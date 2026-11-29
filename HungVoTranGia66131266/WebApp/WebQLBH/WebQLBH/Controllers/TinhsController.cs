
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
        return View(_context.Tinh_DS());
    }

    // GET: TINHS/Details/5
    public async Task<IActionResult> Details(Tinh t)
    {
        return View(_context.Tinh_CT(t.MaTinh));
    }

    // GET: TINHS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TINHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaTinh,TenTinh")] Tinh t)
    {
        _context.Tinh_Them(t);
        return RedirectToAction(nameof(Index));
    }

    // GET: TINHS/Edit/5
    public async Task<IActionResult> Edit(Tinh t)
    {
        return View(_context.Tinh_CT(t.MaTinh));
    }

    // POST: TINHS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(byte matinh, [Bind("MaTinh,TenTinh")] Tinh t)
    {
        _context.Tinh_Sua(t);
        return RedirectToAction(nameof(Index));
    }

    // GET: TINHS/Delete/5
    public async Task<IActionResult> Delete(Tinh t)
    {
        return View(_context.Tinh_CT(t.MaTinh));
    }

    // POST: TINHS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Tinh t)
    {
        _context.Tinh_Xoa(t.MaTinh);
        return RedirectToAction(nameof(Index));
    }

    private bool TinhExists(byte? matinh)
    {
        return _context.Tinhs.Any(e => e.MaTinh == matinh);
    }
}
