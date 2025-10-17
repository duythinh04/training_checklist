using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using training_checklist.Models;

namespace training_checklist.Controllers
{
    [Authorize]
    public class HistoryController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HistoryController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role = User.FindFirstValue(ClaimTypes.Role);

            var query = _db.Checklists
                .Include(c => c.Store)
                .Include(c => c.AuditorUser)
                .OrderByDescending(c => c.Id)
                .AsQueryable();

            if (role == "Auditor")
            {
                query = query.Where(c => c.AuditorUserId == userId);
            }
            else if (role == "Store")
            {
                var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
                    if (user?.StoreId != null)
                    {
                        query = query.Where(c => c.StoreId == user.StoreId);
                    }
                    else
                    {
                        query = query.Where(c => false);
                    }
            }

            var list = await query.ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var c = await _db.Checklists
                .Include(x => x.Store)
                .Include(x => x.AuditorUser)
                .Include(x => x.Items).ThenInclude(i => i.Question)
                .Include(x => x.Items).ThenInclude(i => i.StoreResponse).ThenInclude(sr => sr.Images)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return NotFound();
            return View(c);
        }
    }
}



