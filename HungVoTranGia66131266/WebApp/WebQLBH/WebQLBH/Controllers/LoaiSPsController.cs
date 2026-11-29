
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

public class LoaiSPsController : Controller
{
    private readonly AppDbContext _context;

    public LoaiSPsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: LOAISPS
    public async Task<IActionResult> Index()
    {
        return View(_context.LoaiSP_DS());
    }

    // GET: LOAISPS/Details/5
    public async Task<IActionResult> Details(LoaiSP lsp)
    {
        return View(_context.LoaiSP_CT(lsp.MaLSP));
    }

    // GET: LOAISPS/Create
    public IActionResult Create()
    {
        ViewBag.NhomSPs = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP");
        return View();
    }

    // POST: LOAISPS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaLSP,TenLSP, MaNSP")] LoaiSP lsp)
    {
        _context.LoaiSP_Them(lsp);
        return RedirectToAction(nameof(Index));
    }

    // GET: LOAISPS/Edit/5
    public async Task<IActionResult> Edit(short MaLSP)
    {
        ViewBag.NhomSPs = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP");
        return View(_context.LoaiSP_CT(MaLSP));
    }

    // POST: LOAISPS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short malsp, [Bind("MaLSP,TenLSP, MaNSP")] LoaiSP lsp)
    {
        _context.LoaiSP_Sua(lsp);
        return RedirectToAction(nameof(Index));
    }

    // GET: LOAISPS/Delete/5
    public async Task<IActionResult> Delete(LoaiSP lsp)
    {
        return View(_context.LoaiSP_CT(lsp.MaLSP));
    }

    // POST: LOAISPS/Delete/5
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
