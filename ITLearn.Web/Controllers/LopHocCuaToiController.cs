using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class LopHocCuaToiController : Controller
{
    private readonly ApplicationDbContext _context;

    public LopHocCuaToiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Hàm helper để lấy thông tin Giảng viên đang đăng nhập
    private async Task<GiangVien?> GetCurrentGiangVien()
    {
        var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
        if (maTaiKhoan == null) return null;
        return await _context.GiangViens.FirstOrDefaultAsync(gv => gv.MaTaiKhoan == maTaiKhoan);
    }

    // GET: /LopHocCuaToi
    // Action này được gọi sau khi giảng viên đăng nhập, hiển thị danh sách lớp.
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("VaiTro") != "GiangVien")
        {
            return RedirectToAction("Login", "Account");
        }

        var giangVien = await GetCurrentGiangVien();
        if (giangVien == null)
        {
            return Unauthorized("Không tìm thấy thông tin giảng viên.");
        }

        ViewData["Title"] = "Lớp học của tôi";

        var lopHocs = await _context.LopHocs
            .Where(l => l.MaGiangVien == giangVien.MaGiangVien)
            .Include(l => l.KhoaHoc)
            .ToListAsync();

        return View(lopHocs);
    }

    // GET: /LopHocCuaToi/ChiTietLop/5
    // Action này hiển thị trang quản lý nội dung chính của một lớp.
    public async Task<IActionResult> ChiTietLop(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var lopHoc = await _context.LopHocs
            .Include(l => l.KhoaHoc)
            .FirstOrDefaultAsync(l => l.MaLopHoc == id);

        if (lopHoc == null)
        {
            return NotFound();
        }

        ViewData["Title"] = lopHoc.TenLopHoc;
        ViewData["SubTitle"] = "Quản lý nội dung";
        ViewBag.LopHoc = lopHoc;

        var chuongs = await _context.Chuongs.Where(c => c.MaLopHoc == id).ToListAsync();

        return View(chuongs);
    }

    // GET (Mở modal): /LopHocCuaToi/ThemChuong/5
    // GET (Mở modal): /LopHocCuaToi/ThemChuong/5
    public IActionResult ThemChuong(int id)
    {
        // Sử dụng ViewModel mới
        var viewModel = new ThemChuongViewModel { MaLopHoc = id };
        return PartialView("_ThemChuongPartial", viewModel);
    }

    // POST (Xử lý form): /LopHocCuaToi/ThemChuong
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemChuong(ThemChuongViewModel viewModel)
    {
        if (ModelState.IsValid)
        {
            // Chuyển đổi từ ViewModel sang Model gốc để lưu vào CSDL
            var chuong = new Chuong
            {
                TenChuong = viewModel.TenChuong,
                MaLopHoc = viewModel.MaLopHoc
            };

            _context.Add(chuong);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // Nếu không hợp lệ, trả về lại form với lỗi
        return PartialView("_ThemChuongPartial", viewModel);
    }
    // GET (Mở modal): /LopHocCuaToi/SuaChuong/5
    public async Task<IActionResult> SuaChuong(int? id)
    {
        if (id == null) return NotFound();

        var chuong = await _context.Chuongs.FindAsync(id);
        if (chuong == null) return NotFound();

        // Trả về partial view cho modal sửa
        return PartialView("_SuaChuongPartial", chuong);
    }

    // POST (Xử lý form): /LopHocCuaToi/SuaChuong/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SuaChuong(int id, [Bind("MaChuong,TenChuong,MaLopHoc")] Chuong chuong)
    {
        if (id != chuong.MaChuong) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(chuong);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Xử lý trường hợp có lỗi xảy ra khi cập nhật
                if (!_context.Chuongs.Any(e => e.MaChuong == chuong.MaChuong))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Json(new { success = true }); // Báo thành công cho AJAX
        }
        // Nếu không hợp lệ, trả về lại form với lỗi
        return PartialView("_SuaChuongPartial", chuong);
    }

    // GET (Mở modal): /LopHocCuaToi/XoaChuong/5
    public async Task<IActionResult> XoaChuong(int? id)
    {
        if (id == null) return NotFound();

        var chuong = await _context.Chuongs.FirstOrDefaultAsync(m => m.MaChuong == id);
        if (chuong == null) return NotFound();

        // Trả về partial view cho modal xác nhận xóa
        return PartialView("_XoaChuongPartial", chuong);
    }

    // POST (Xử lý form): /LopHocCuaToi/XoaChuong/5
    [HttpPost, ActionName("XoaChuong")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XoaChuongConfirmed(int MaChuong)
    {
        var chuong = await _context.Chuongs.FindAsync(MaChuong);
        if (chuong != null)
        {
            _context.Chuongs.Remove(chuong);
            await _context.SaveChangesAsync();
        }

        return Json(new { success = true }); // Báo thành công cho AJAX
    }
}