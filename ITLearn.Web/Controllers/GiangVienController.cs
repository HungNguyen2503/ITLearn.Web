using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class GiangVienController : Controller
{
    private readonly ApplicationDbContext _context;

    public GiangVienController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /GiangVien
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }

        // Đặt thông tin breadcrumb
        ViewData["Title"] = "Quản lý Giảng viên";

        var danhSachGiangVien = await _context.GiangViens
                                              .Include(gv => gv.TaiKhoan)
                                              .ToListAsync();
        return View(danhSachGiangVien);
    }

    // GET: /GiangVien/Create
    public IActionResult Create()
    {
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }

        // Đặt thông tin breadcrumb
        ViewData["Title"] = "Quản lý Giảng viên";
        ViewData["SubTitle"] = "Thêm mới";

        return View();
    }

    // POST: /GiangVien/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GiangVienCreateViewModel viewModel)
    {
        // SỬA LỖI: Thay Forbid() bằng RedirectToAction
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
                return View(viewModel);
            }

            var newTaiKhoan = new TaiKhoan
            {
                TenDangNhap = viewModel.TenDangNhap,
                MatKhau = viewModel.MatKhau,
                VaiTro = "GiangVien",
                TrangThai = true
            };
            _context.Add(newTaiKhoan);
            await _context.SaveChangesAsync();

            var newGiangVien = new GiangVien
            {
                HoTen = viewModel.HoTen,
                Email = viewModel.Email,
                SoDienThoai = viewModel.SoDienThoai,
                DiaChi = viewModel.DiaChi,
                ChuyenMon = viewModel.ChuyenMon,
                MaTaiKhoan = newTaiKhoan.MaTaiKhoan
            };
            _context.Add(newGiangVien);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        return View(viewModel);
    }

    // GET: /GiangVien/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }
        if (id == null) return NotFound();

        var giangVien = await _context.GiangViens.Include(g => g.TaiKhoan).FirstOrDefaultAsync(g => g.MaGiangVien == id);
        if (giangVien == null) return NotFound();

        // Đặt thông tin breadcrumb
        ViewData["Title"] = "Quản lý Giảng viên";
        ViewData["SubTitle"] = "Sửa thông tin";

        var viewModel = new GiangVienEditViewModel 
        {
            MaGiangVien = giangVien.MaGiangVien,
            MaTaiKhoan = giangVien.MaTaiKhoan,
            HoTen = giangVien.HoTen,
            Email = giangVien.Email,
            SoDienThoai = giangVien.SoDienThoai,
            DiaChi = giangVien.DiaChi,
            ChuyenMon = giangVien.ChuyenMon,
            TrangThai = giangVien.TaiKhoan.TrangThai
        };

        // Trả về Partial View
        return PartialView("_EditPartial", viewModel);
    }

    // POST: /GiangVien/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GiangVienEditViewModel viewModel)
    {
        // SỬA LỖI: Thay Forbid() bằng RedirectToAction
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }

        if (id != viewModel.MaGiangVien)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var giangVienToUpdate = await _context.GiangViens.FindAsync(viewModel.MaGiangVien);
            var taiKhoanToUpdate = await _context.TaiKhoans.FindAsync(viewModel.MaTaiKhoan);

            if (giangVienToUpdate == null || taiKhoanToUpdate == null) return NotFound();

            giangVienToUpdate.HoTen = viewModel.HoTen;
            giangVienToUpdate.Email = viewModel.Email;
            giangVienToUpdate.SoDienThoai = viewModel.SoDienThoai;
            giangVienToUpdate.DiaChi = viewModel.DiaChi;
            giangVienToUpdate.ChuyenMon = viewModel.ChuyenMon;
            taiKhoanToUpdate.TrangThai = viewModel.TrangThai;

            _context.Update(giangVienToUpdate);
            _context.Update(taiKhoanToUpdate);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        return View(viewModel);
    }

    // GET: /GiangVien/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }
        if (id == null) return NotFound();

        var giangVien = await _context.GiangViens.Include(g => g.TaiKhoan).FirstOrDefaultAsync(m => m.MaGiangVien == id);
        if (giangVien == null) return NotFound();

        // Đặt thông tin breadcrumb
        ViewData["Title"] = "Quản lý Giảng viên";
        ViewData["SubTitle"] = "Xác nhận xóa";

        return PartialView("_DeletePartial", giangVien);
    }

    // POST: /GiangVien/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        // SỬA LỖI: Thay Forbid() bằng RedirectToAction
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }

        var giangVien = await _context.GiangViens.FindAsync(id);
        if (giangVien != null)
        {
            var taiKhoan = await _context.TaiKhoans.FindAsync(giangVien.MaTaiKhoan);

            _context.GiangViens.Remove(giangVien);
            if (taiKhoan != null)
            {
                _context.TaiKhoans.Remove(taiKhoan);
            }

            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
    // GET: /GiangVien/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (HttpContext.Session.GetString("VaiTro") != "QuanTriVien")
        {
            return RedirectToAction("Login", "Account");
        }
        if (id == null) return NotFound();

        var giangVien = await _context.GiangViens.Include(g => g.TaiKhoan).FirstOrDefaultAsync(m => m.MaGiangVien == id);
        if (giangVien == null) return NotFound();

        // Đặt thông tin breadcrumb
        ViewData["Title"] = "Quản lý Giảng viên";
        ViewData["SubTitle"] = "Chi tiết";

        return PartialView("_DetailsPartial", giangVien);
    }
}