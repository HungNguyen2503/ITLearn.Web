using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class LopHocController : Controller
{
    private readonly ApplicationDbContext _context;

    public LopHocController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Hàm helper để lấy danh sách cho dropdown
    private async Task PopulateDropdowns(LopHocViewModel viewModel)
    {
        viewModel.DanhSachKhoaHoc = await _context.KhoaHocs
            .Select(kh => new SelectListItem { Value = kh.MaKhoaHoc.ToString(), Text = kh.TenKhoaHoc })
            .ToListAsync();
        viewModel.DanhSachGiangVien = await _context.GiangViens
            .Select(gv => new SelectListItem { Value = gv.MaGiangVien.ToString(), Text = gv.HoTen })
            .ToListAsync();
    }

    // GET: LopHoc
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }
        ViewData["Title"] = "Quản lý Lớp học";
        var lopHocs = await _context.LopHocs
            .Include(l => l.KhoaHoc)
            .Include(l => l.GiangVien)
            .ToListAsync();
        return View(lopHocs);
    }

    // GET: LopHoc/Create
    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Quản lý Lớp học";
        ViewData["SubTitle"] = "Thêm mới";
        var viewModel = new LopHocViewModel();
        await PopulateDropdowns(viewModel);
        return PartialView("_CreatePartial", viewModel);
    }

    // POST: LopHoc/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LopHocViewModel viewModel)
    {
        if (ModelState.IsValid)
        {
            var lopHoc = new LopHoc
            {
                TenLopHoc = viewModel.TenLopHoc,
                MoTa = viewModel.MoTa,
                TrangThai = viewModel.TrangThai,
                MaKhoaHoc = viewModel.MaKhoaHoc,
                MaGiangVien = viewModel.MaGiangVien
            };
            _context.Add(lopHoc);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateDropdowns(viewModel);
        return PartialView("_CreatePartial", viewModel);
    }

    // GET: LopHoc/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var lopHoc = await _context.LopHocs.FindAsync(id);
        if (lopHoc == null) return NotFound();

        var viewModel = new LopHocViewModel
        {
            MaLopHoc = lopHoc.MaLopHoc,
            TenLopHoc = lopHoc.TenLopHoc,
            MoTa = lopHoc.MoTa,
            TrangThai = lopHoc.TrangThai,
            MaKhoaHoc = lopHoc.MaKhoaHoc,
            MaGiangVien = lopHoc.MaGiangVien
        };

        await PopulateDropdowns(viewModel);
        ViewData["Title"] = "Quản lý Lớp học";
        ViewData["SubTitle"] = "Sửa thông tin";
        return PartialView("_EditPartial", viewModel);
    }

    // POST: LopHoc/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LopHocViewModel viewModel)
    {
        if (id != viewModel.MaLopHoc) return NotFound();

        if (ModelState.IsValid)
        {
            var lopHoc = await _context.LopHocs.FindAsync(id);
            if (lopHoc == null) return NotFound();

            lopHoc.TenLopHoc = viewModel.TenLopHoc;
            lopHoc.MoTa = viewModel.MoTa;
            lopHoc.TrangThai = viewModel.TrangThai;
            lopHoc.MaKhoaHoc = viewModel.MaKhoaHoc;
            lopHoc.MaGiangVien = viewModel.MaGiangVien;

            _context.Update(lopHoc);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateDropdowns(viewModel);
        return PartialView("_EditPartial", viewModel);
    }

    // GET: LopHoc/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var lopHoc = await _context.LopHocs
            .Include(l => l.KhoaHoc) // Include related KhoaHoc data
            .Include(l => l.GiangVien) // Include related GiangVien data
            .FirstOrDefaultAsync(m => m.MaLopHoc == id);

        if (lopHoc == null) return NotFound();

        ViewData["Title"] = "Quản lý Lớp học";
        ViewData["SubTitle"] = "Chi tiết";
        return PartialView("_DetailsPartial", lopHoc);
    }

    // GET: LopHoc/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var lopHoc = await _context.LopHocs.FindAsync(id);
        if (lopHoc == null) return NotFound();

        ViewData["Title"] = "Quản lý Lớp học";
        ViewData["SubTitle"] = "Xác nhận xóa";
        return PartialView("_DeletePartial", lopHoc);
    }

    // POST: LopHoc/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var lopHoc = await _context.LopHocs.FindAsync(id);
        if (lopHoc != null)
        {
            _context.LopHocs.Remove(lopHoc);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}