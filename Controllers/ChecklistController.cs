using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using training_checklist.Models;
using training_checklist.ViewModels.Checklists;

namespace training_checklist.Controllers
{
    [Authorize(Roles = "Auditor")]
    public class ChecklistController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ChecklistController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var questions = await _db.Questions.Where(q => q.IsActive).ToListAsync();
            var vm = new ChecklistCreateViewModel
            {
                Questions = questions.Select(q => new QuestionItem
                {
                    QuestionId = q.Id,
                    QuestionText = q.Text,
                    IsPass = true
                }).ToList()
            };
            ViewBag.Stores = await _db.Stores.OrderBy(s => s.Name).ToListAsync();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ChecklistCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Stores = await _db.Stores.OrderBy(s => s.Name).ToListAsync();
                return View(vm);
            }

            var auditorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var checklist = new training_checklist.Models.Checklist
            {
                StoreId = vm.StoreId,
                AuditorUserId = auditorId,
                Status = "PendingStoreResponse"
            };

            foreach (var q in vm.Questions)
            {
                checklist.Items.Add(new Models.ChecklistItem
                {
                    QuestionId = q.QuestionId,
                    IsPass = q.IsPass,
                    Reason = q.IsPass ? null : q.Reason
                });
            }

            _db.Checklists.Add(checklist);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index", "Auditor");
        }
    }
}


