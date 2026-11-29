
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;
using WebQLBH.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

public class SanPhamsController : Controller
{
    private readonly AppDbContext _context;

    public SanPhamsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: SANPHAMS
    public async Task<IActionResult> Index()    
    {
        return View(_context.SanPham_DS());
    }

    // GET: SANPHAMS/Details/5
    public async Task<IActionResult> Details(SanPham sp)
    {
        return View(_context.SanPham_CT(sp.MaSP));
    }

    // GET: SANPHAMS/Create
    public IActionResult Create()
    {
        ViewBag.LoaiSPs = new SelectList(_context.LoaiSP_DS(), "MaLSP", "TenLSP");
        ViewBag.DonViTinhs = new SelectList(_context.DonViTinh_DS(), "MaDVT", "TenDVT");
        return View();
    }

    // POST: SANPHAMS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaSP,TenSP,DonGia,AnhSP,MoTaTT,ThongTinCT,MaLSP,MaDVT")] SanPham sp)
    {
        _context.SanPham_Them(sp);
        return RedirectToAction(nameof(Index));
    }

    // GET: SANPHAMS/Edit/5
    public async Task<IActionResult> Edit(string MaSP)
    {
        ViewBag.LoaiSPs = new SelectList(_context.LoaiSP_DS(), "MaLSP", "TenLSP");
        ViewBag.DonViTinhs = new SelectList(_context.DonViTinh_DS(), "MaDVT", "TenDVT");
        return View(_context.SanPham_CT(MaSP));
    }

    // POST: SANPHAMS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string masp, [Bind("MaSP,TenSP,DonGia,AnhSP,MoTaTT,ThongTinCT,MaLSP,MaDVT")] SanPham sp)
    {
        _context.SanPham_Sua(sp);
        return RedirectToAction(nameof(Index));
    }

    // GET: SANPHAMS/Delete/5
    public async Task<IActionResult> Delete(SanPham sp)
    {
        return View(_context.SanPham_CT(sp.MaSP));
    }

    // POST: SANPHAMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(SanPham sp)
    {
        _context.SanPham_Xoa(sp.MaSP);
        return RedirectToAction(nameof(Index));
    }

    private bool SanPhamExists(string? masp)
    {
        return _context.SanPhams.Any(e => e.MaSP == masp);
    }
}
