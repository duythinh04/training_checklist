using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using training_checklist.Models;

namespace training_checklist.Controllers
{
    [Authorize(Roles = "Auditor")]
    public class QuestionController : Controller
    {
        private readonly ApplicationDbContext _db;
        public QuestionController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _db.Questions.OrderByDescending(x => x.Id).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Question model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Questions.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var q = await _db.Questions.FindAsync(id);
            if (q == null) return NotFound();
            return View(q);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Question model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Questions.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var q = await _db.Questions.FindAsync(id);
            if (q != null)
            {
                _db.Questions.Remove(q);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}



