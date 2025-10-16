using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Account/Login
    // Hiển thị trang đăng nhập
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // POST: /Account/Login
    // Xử lý khi người dùng nhấn nút "Đăng nhập"
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string tenDangNhap, string matKhau)
    {
        // 1. Kiểm tra đầu vào
        if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
        {
            ViewData["ErrorMessage"] = "Tên đăng nhập và mật khẩu không được để trống.";
            return View();
        }

        // 2. Tìm tài khoản trong CSDL
        var taiKhoan = await _context.TaiKhoans
            .FirstOrDefaultAsync(tk => tk.TenDangNhap == tenDangNhap && tk.MatKhau == matKhau);

        // 3. Xử lý kết quả
        if (taiKhoan == null)
        {
            ViewData["ErrorMessage"] = "Sai tên đăng nhập hoặc mật khẩu.";
            return View();
        }

        if (!taiKhoan.TrangThai)
        {
            ViewData["ErrorMessage"] = "Tài khoản của bạn đã bị khóa.";
            return View();
        }

        // 4. Lưu thông tin đăng nhập vào Session
        HttpContext.Session.SetString("TenDangNhap", taiKhoan.TenDangNhap);
        HttpContext.Session.SetInt32("MaTaiKhoan", taiKhoan.MaTaiKhoan);
        HttpContext.Session.SetString("VaiTro", taiKhoan.VaiTro);

        // 5. Chuyển hướng đến trang chủ
        if (taiKhoan.VaiTro == "QuanTriVien")
        {
            return RedirectToAction("Index", "GiangVien"); // Hoặc một trang dashboard cho admin sau này
        }
        else if (taiKhoan.VaiTro == "GiangVien")
        {
            return RedirectToAction("Index", "LopHocCuaToi"); // Controller mới chúng ta sẽ tạo
        }
        else
        {
            // Tạm thời cho Học viên về trang chủ
            return RedirectToAction("Index", "Home");
        }
    }

    // POST: /Account/Logout
    // Xử lý khi người dùng nhấn nút "Đăng xuất"
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear(); // Xóa tất cả session
        return RedirectToAction("Index", "Home");
    }
}