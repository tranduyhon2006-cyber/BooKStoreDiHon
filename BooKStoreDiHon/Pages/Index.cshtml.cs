using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BooKStoreDiHon.Models;

public class IndexModel : PageModel
{
    private readonly BookStoreContext _context;
    public IndexModel(BookStoreContext context) { _context = context; }

    public IList<SACH> Sachs { get; set; }
    public IList<CHUDE> ChuDes { get; set; }
    public IList<NHAXUATBAN> NhaXuatBans { get; set; }
    public IList<TACGIA> TacGias { get; set; }
    public string CurrentFilter { get; set; }

    public async Task OnGetAsync(string searchString, int? maCD, int? maNXB, int? maTG)
    {
        CurrentFilter = searchString;
        ChuDes = await _context.CHUDEs.ToListAsync();
        NhaXuatBans = await _context.NHAXUATBANs.ToListAsync();
        TacGias = await _context.TACGIAs.ToListAsync();

        IQueryable<SACH> sachIQ = _context.SACHs.Include(s => s.ChuDe).Include(s => s.NhaXuatBan);

        if (!string.IsNullOrEmpty(searchString))
            sachIQ = sachIQ.Where(s => s.TenSach.Contains(searchString));
        if (maCD.HasValue)
            sachIQ = sachIQ.Where(s => s.MaCD == maCD);
        if (maNXB.HasValue)
            sachIQ = sachIQ.Where(s => s.MaNXB == maNXB);
        if (maTG.HasValue)
        {
            var sachIds = _context.VIETSACHs.Where(vs => vs.MaTG == maTG).Select(vs => vs.MaSach);
            sachIQ = sachIQ.Where(s => sachIds.Contains(s.MaSach));
        }

        Sachs = await sachIQ.Take(10).ToListAsync();
    }
}