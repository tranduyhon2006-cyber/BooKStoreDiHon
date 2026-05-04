using BooKStoreDiHon.Models; // Kiểm tra lại namespace này cho đúng với project của ông
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BooKStoreDiHon.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly BookStoreContext _context;

        public DetailsModel(BookStoreContext context)
        {
            _context = context;
        }
        public SACH Sach { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            Sach = await _context.SACHs
                .Include(s => s.ChuDe)
                .Include(s => s.NhaXuatBan)
                .FirstOrDefaultAsync(m => m.MaSach == id);

            if (Sach == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}