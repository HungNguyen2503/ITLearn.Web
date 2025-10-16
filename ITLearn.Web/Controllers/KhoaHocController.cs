using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class KhoaHocController : Controller
{
    private readonly ApplicationDbContext _context;

    public KhoaHocController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: KhoaHoc
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }
        ViewData["Title"] = "Quản lý Khóa học";
        return View(await _context.KhoaHocs.ToListAsync());
    }

    // GET: KhoaHoc/Create
    public IActionResult Create()
    {
        ViewData["Title"] = "Quản lý Khóa học";
        ViewData["SubTitle"] = "Thêm mới";
        return PartialView("_CreatePartial", new KhoaHoc());
    }

    // POST: KhoaHoc/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TenKhoaHoc,MoTa,ThoiGianBatDau,ThoiGianKetThuc")] KhoaHoc khoaHoc)
    {
        if (ModelState.IsValid)
        {
            _context.Add(khoaHoc);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return PartialView("_CreatePartial", khoaHoc);
    }

    // GET: KhoaHoc/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var khoaHoc = await _context.KhoaHocs.FirstOrDefaultAsync(m => m.MaKhoaHoc == id);
        if (khoaHoc == null) return NotFound();

        ViewData["Title"] = "Quản lý Khóa học";
        ViewData["SubTitle"] = "Chi tiết";
        return PartialView("_DetailsPartial", khoaHoc);
    }

    // GET: KhoaHoc/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var khoaHoc = await _context.KhoaHocs.FindAsync(id);
        if (khoaHoc == null) return NotFound();

        ViewData["Title"] = "Quản lý Khóa học";
        ViewData["SubTitle"] = "Sửa thông tin";
        return PartialView("_EditPartial", khoaHoc);
    }

    // POST: KhoaHoc/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("MaKhoaHoc,TenKhoaHoc,MoTa,ThoiGianBatDau,ThoiGianKetThuc")] KhoaHoc khoaHoc)
    {
        if (id != khoaHoc.MaKhoaHoc) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(khoaHoc);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return PartialView("_EditPartial", khoaHoc);
    }

    // GET: KhoaHoc/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var khoaHoc = await _context.KhoaHocs.FirstOrDefaultAsync(m => m.MaKhoaHoc == id);
        if (khoaHoc == null) return NotFound();

        ViewData["Title"] = "Quản lý Khóa học";
        ViewData["SubTitle"] = "Xác nhận xóa";
        return PartialView("_DeletePartial", khoaHoc);
    }

    // POST: KhoaHoc/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var khoaHoc = await _context.KhoaHocs.FindAsync(id);
        if (khoaHoc != null) _context.KhoaHocs.Remove(khoaHoc);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}