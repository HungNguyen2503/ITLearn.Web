using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class HocVienController : Controller
{
    private readonly ApplicationDbContext _context;

    public HocVienController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: HocVien
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }
        ViewData["Title"] = "Quản lý Học viên";
        var hocViens = await _context.HocViens.Include(h => h.TaiKhoan).ToListAsync();
        return View(hocViens);
    }

    // GET: HocVien/Create
    public IActionResult Create()
    {
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }
        ViewData["Title"] = "Quản lý Học viên";
        ViewData["SubTitle"] = "Thêm mới";
        return View();
    }

    // POST: HocVien/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HocVienCreateViewModel viewModel)
    {
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }
        if (ModelState.IsValid)
        {
            var taiKhoanExisted = await _context.TaiKhoans.AnyAsync(tk => tk.TenDangNhap == viewModel.TenDangNhap);
            if (taiKhoanExisted)
            {
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập này đã tồn tại.");
                ViewData["Title"] = "Quản lý Học viên";
                ViewData["SubTitle"] = "Thêm mới";
                return View(viewModel);
            }

            var newTaiKhoan = new TaiKhoan
            {
                TenDangNhap = viewModel.TenDangNhap,
                MatKhau = viewModel.MatKhau,
                VaiTro = "HocVien",
                TrangThai = true
            };
            _context.Add(newTaiKhoan);
            await _context.SaveChangesAsync();

            var newHocVien = new HocVien
            {
                HoTen = viewModel.HoTen,
                Email = viewModel.Email,
                SoDienThoai = viewModel.SoDienThoai,
                DiaChi = viewModel.DiaChi,
                MaTaiKhoan = newTaiKhoan.MaTaiKhoan
            };
            _context.Add(newHocVien);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["Title"] = "Quản lý Học viên";
        ViewData["SubTitle"] = "Thêm mới";
        return View(viewModel);
    }

    // === BỔ SUNG CÁC ACTION MỚI ===

    // GET: HocVien/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var hocVien = await _context.HocViens.Include(h => h.TaiKhoan).FirstOrDefaultAsync(m => m.MaHocVien == id);
        if (hocVien == null) return NotFound();
        ViewData["Title"] = "Quản lý Học viên";
        ViewData["SubTitle"] = "Chi tiết";
        return PartialView("_DetailsPartial", hocVien);
    }

    // GET: HocVien/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var hocVien = await _context.HocViens.Include(h => h.TaiKhoan).FirstOrDefaultAsync(h => h.MaHocVien == id);
        if (hocVien == null) return NotFound();

        var viewModel = new HocVienEditViewModel
        {
            MaHocVien = hocVien.MaHocVien,
            MaTaiKhoan = hocVien.MaTaiKhoan,
            HoTen = hocVien.HoTen,
            Email = hocVien.Email,
            SoDienThoai = hocVien.SoDienThoai,
            DiaChi = hocVien.DiaChi,
            TrangThai = hocVien.TaiKhoan.TrangThai
        };
        ViewData["Title"] = "Quản lý Học viên";
        ViewData["SubTitle"] = "Sửa thông tin";
        return PartialView("_EditPartial", viewModel);
    }

    // POST: HocVien/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HocVienEditViewModel viewModel)
    {
        if (id != viewModel.MaHocVien) return NotFound();

        if (ModelState.IsValid)
        {
            var hocVienToUpdate = await _context.HocViens.FindAsync(viewModel.MaHocVien);
            var taiKhoanToUpdate = await _context.TaiKhoans.FindAsync(viewModel.MaTaiKhoan);

            if (hocVienToUpdate == null || taiKhoanToUpdate == null) return NotFound();

            hocVienToUpdate.HoTen = viewModel.HoTen;
            hocVienToUpdate.Email = viewModel.Email;
            hocVienToUpdate.SoDienThoai = viewModel.SoDienThoai;
            hocVienToUpdate.DiaChi = viewModel.DiaChi;
            taiKhoanToUpdate.TrangThai = viewModel.TrangThai;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return PartialView("_EditPartial", viewModel);
    }

    // GET: HocVien/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var hocVien = await _context.HocViens.Include(h => h.TaiKhoan).FirstOrDefaultAsync(m => m.MaHocVien == id);
        if (hocVien == null) return NotFound();
        ViewData["Title"] = "Quản lý Học viên";
        ViewData["SubTitle"] = "Xác nhận xóa";
        return PartialView("_DeletePartial", hocVien);
    }

    // POST: HocVien/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hocVien = await _context.HocViens.FindAsync(id);
        if (hocVien != null)
        {
            var taiKhoan = await _context.TaiKhoans.FindAsync(hocVien.MaTaiKhoan);

            _context.HocViens.Remove(hocVien);
            if (taiKhoan != null) _context.TaiKhoans.Remove(taiKhoan);

            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}