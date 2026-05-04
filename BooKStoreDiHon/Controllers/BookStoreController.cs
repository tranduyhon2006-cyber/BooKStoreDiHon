using BooKStoreDiHon.Models;
using BooKStoreDiHon.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Security.Claims;
using System.Text;

namespace BooKStoreDiHon.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookStoreController : ControllerBase
    {
        private readonly BookStoreContext _context;
        private readonly IConfiguration _configuration;

        public BookStoreController(BookStoreContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }


        public class DangNhapRequest
        {
            public string TaiKhoan { get; set; }
            public string MatKhau { get; set; }
        }
        [HttpPost("dangnhap")]
        public IActionResult DangNhap([FromBody] DangNhapRequest request)
        {
            var user = _context.KHACHHANGs.FirstOrDefault(u => u.TaiKhoan == request.TaiKhoan);

            if (user == null) return BadRequest(new { message = "Sai tài khoản hoặc mật khẩu" });

            return Ok(new { message = "Đăng nhập thành công!", chucVu = user.ChucVu });
        }
        public class DangKyRequest
        {
            public string TaiKhoanDK { get; set; }
            public string HoTenDK { get; set; }
            public string MatKhauDK { get; set; }
            public string SdtDK { get; set; }
            public string EmailDK { get; set; }
        }
        [HttpPost("dangky")]
        public IActionResult DangKy([FromBody] DangKyRequest request)
        {
            var user = _context.KHACHHANGs.FirstOrDefault(u => u.TaiKhoan == request.TaiKhoanDK);
            if (user == null)
            {
                var KhachMoi = new KHACHHANG
                {
                    TaiKhoan = request.TaiKhoanDK,
                    MatKhau = request.MatKhauDK,
                    HoTen = request.HoTenDK,
                    Email = request.EmailDK,
                    DienThoaiKH = request.SdtDK,
                    DiaChiKH = "Chưa có",
                    NgaySinh = DateTime.Now,
                    ChucVu = "KH"
                };
                _context.KHACHHANGs.Add(KhachMoi);
                _context.SaveChanges();
                return Ok(new
                {
                    message = "Đăng ký thành công",
                });
            }
            return BadRequest("Đăng ký thất bại! Tên đăng nhập đã tồn tại");
        }
    }
}
