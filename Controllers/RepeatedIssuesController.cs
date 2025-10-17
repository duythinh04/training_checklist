/*using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using training_checklist.Models;

namespace training_checklist.Controllers
{
    [Authorize]
    public class RepeatedIssiesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public RepeatedIssiesController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> RepeatedIssues()
        {
            var repeatedIssues = await _db.Checklists
                .Join(_db.ChecklistItems,
                    cl => cl.Id,
                    cli => cli.ChecklistId,
                    (cl, cli) => new { cl.StoreId, cli.QuestionId, cli.IsPass })
                .Where(x => x.IsPass == false)
                .GroupBy(x => new { x.StoreId, x.QuestionId })
                .Select(g => new 
                {
                    StoreId = g.Key.StoreId,
                    QuestionId = g.Key.QuestionId,
                    FailCount = g.Count()
                })
                .Where(x => x.FailCount >= 2)
                .OrderByDescending(x => x.FailCount)
                .ToListAsync();

            return View(repeatedIssues);
        }


    }
}*/