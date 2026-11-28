
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;

public class LoaiSPsController : Controller
{
    private readonly AppDbContext _context;

    public LoaiSPsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: NHOMSPS
    public async Task<IActionResult> Index()
    {
        return View(_context.LoaiSP_DS());
    }

    // GET: NHOMSPS/Details/5
    public async Task<IActionResult> Details(LoaiSP lsp)
    {
        return View(_context.LoaiSP_CT((byte)lsp.MaLSP));
    }

    // GET: NHOMSPS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: NHOMSPS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaLSP,TenLSP, MaNSP")] LoaiSP lsp)
    {
        _context.LoaiSP_Them(lsp);
        return RedirectToAction(nameof(Index));
    }

    // GET: NHOMSPS/Edit/5
    public async Task<IActionResult> Edit(LoaiSP lsp)
    {
        return View(_context.LoaiSP_CT((byte)lsp.MaLSP));
    }

    // POST: NHOMSPS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short malsp, [Bind("MaLSP,TenLSP, MaNSP")] LoaiSP lsp)
    {
        _context.LoaiSP_Sua(lsp);
        return RedirectToAction(nameof(Index));
    }

    // GET: NHOMSPS/Delete/5
    public async Task<IActionResult> Delete(LoaiSP lsp)
    {
        return View(_context.LoaiSP_CT((byte)lsp.MaLSP));
    }

    // POST: NHOMSPS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(LoaiSP lsp)
    {
        _context.LoaiSP_Xoa(lsp.MaLSP);
        return RedirectToAction(nameof(Index));
    }


    private bool LoaiSPExists(short? malsp)
    {
        return _context.LoaiSPs.Any(e => e.MaLSP == malsp);
    }
}
