using BooKStoreDiHon.Models;
using Microsoft.EntityFrameworkCore;

namespace BooKStoreDiHon.Data
{
    public class CoSoDuLieuKetNoi : DbContext
    {
        public CoSoDuLieuKetNoi(DbContextOptions<CoSoDuLieuKetNoi> options)
            : base(options)
        {
        }
        public DbSet<KHACHHANG> KHACHHANG { get; set; }
    }
}