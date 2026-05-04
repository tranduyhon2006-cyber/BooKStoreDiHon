using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BooKStoreDiHon.Models
{
    public class CHUDE { [Key] public int MaCD { get; set; } public string TenChuDe { get; set; } }

    public class NHAXUATBAN { [Key] public int MaNXB { get; set; } public string TenNXB { get; set; } public string DiaChi { get; set; } public string DienThoai { get; set; } }

    public class TACGIA { [Key] public int MaTG { get; set; } public string TenTG { get; set; } public string DiaChi { get; set; } public string TieuSu { get; set; } public string DienThoai { get; set; } }

    public class SACH
    {
        [Key] public int MaSach { get; set; }
        public string TenSach { get; set; }
        public decimal GiaBan { get; set; }
        public string MoTa { get; set; }
        public string AnhBia { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public int SoLuongTon { get; set; }
        public int MaCD { get; set; }
        public int MaNXB { get; set; }
        [ForeignKey("MaCD")] public CHUDE ChuDe { get; set; }
        [ForeignKey("MaNXB")] public NHAXUATBAN NhaXuatBan { get; set; }
    }

    public class VIETSACH
    {
        public int MaTG { get; set; }
        public int MaSach { get; set; }
        public string VaiTro { get; set; }
        [ForeignKey("MaTG")] public TACGIA TacGia { get; set; }
        [ForeignKey("MaSach")] public SACH Sach { get; set; }
    }

    // Bổ sung thêm class KHACHHANG nếu sau này ông cần dùng tới
    public class KHACHHANG
    {
        [Key] public int MaKH { get; set; }
        public string HoTen { get; set; }
        public string TaiKhoan { get; set; }
        public string MatKhau { get; set; }
        public string Email { get; set; }
        public string DiaChiKH { get; set; }
        public string DienThoaiKH { get; set; }
        public DateTime NgaySinh { get; set; }
        public string ChucVu { get; set; }
    }

    public class BookStoreContext : DbContext
    {
        public BookStoreContext(DbContextOptions<BookStoreContext> options) : base(options) { }

        public DbSet<CHUDE> CHUDEs { get; set; }
        public DbSet<NHAXUATBAN> NHAXUATBANs { get; set; }
        public DbSet<SACH> SACHs { get; set; }
        public DbSet<TACGIA> TACGIAs { get; set; }
        public DbSet<VIETSACH> VIETSACHs { get; set; }
        public DbSet<KHACHHANG> KHACHHANGs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Ánh xạ thủ công về đúng tên bảng trong SQL (Bỏ qua quy tắc thêm 's' của EF)
            modelBuilder.Entity<CHUDE>().ToTable("CHUDE");
            modelBuilder.Entity<NHAXUATBAN>().ToTable("NHAXUATBAN");
            modelBuilder.Entity<SACH>().ToTable("SACH");
            modelBuilder.Entity<TACGIA>().ToTable("TACGIA");
            modelBuilder.Entity<VIETSACH>().ToTable("VIETSACH");
            modelBuilder.Entity<KHACHHANG>().ToTable("KHACHHANG");

            // 2. Định nghĩa khóa chính phức hợp cho bảng VIETSACH
            modelBuilder.Entity<VIETSACH>().HasKey(vs => new { vs.MaTG, vs.MaSach });
        }
    }
}