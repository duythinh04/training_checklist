using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using training_checklist.Models;
using training_checklist.Models.StoreResponses;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;

namespace training_checklist.Controllers
{
    [Authorize(Roles = "Store")]
    public class StoreResponseController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;
        public StoreResponseController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);


            var storeId = await _db.Users
                .Where(u => u.Id == userId)
                .Select(u => u.StoreId)
                .FirstOrDefaultAsync();

                if (storeId == null)
                {
                    return Unauthorized();
                }

            var storeChecklists = await _db.Checklists
                .Include(c => c.Items).ThenInclude(i => i.Question)
                .Where(c => c.Status == "PendingStoreResponse" && c.StoreId == storeId)
                .OrderByDescending(c => c.Id)
                .ToListAsync();
            return View(storeChecklists);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var checklist = await _db.Checklists
                .Include(c => c.Items).ThenInclude(i => i.Question)
                .Include(c => c.Items).ThenInclude(i => i.StoreResponse)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (checklist == null) return NotFound();

            var vm = new StoreResponseEditViewModel
            {
                ChecklistId = checklist.Id,
                Items = checklist.Items
                    .Where(i => !i.IsPass)
                    .Select(i => new StoreResponseListItem
                    {
                        ChecklistItemId = i.Id,
                        QuestionText = i.Question.Text,
                        AuditorReason = i.Reason,
                        Cause = i.StoreResponse?.Cause,
                        FixPlan = i.StoreResponse?.FixPlan
                    }).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(StoreResponseEditViewModel vm)
        {
            var checklist = await _db.Checklists.Include(c => c.Items).ThenInclude(i => i.StoreResponse)
                .FirstOrDefaultAsync(c => c.Id == vm.ChecklistId);
            if (checklist == null) return NotFound();

            foreach (var item in vm.Items)
            {
                var ci = checklist.Items.First(x => x.Id == item.ChecklistItemId);
                if (ci.StoreResponse == null)
                {
                    ci.StoreResponse = new Models.StoreResponse
                    {
                        ChecklistItemId = ci.Id,
                        Cause = item.Cause,
                        FixPlan = item.FixPlan
                    };
                }
                else
                {
                    ci.StoreResponse.Cause = item.Cause;
                    ci.StoreResponse.FixPlan = item.FixPlan;
                }

                // Handle file uploads for this item
                var prefix = $"files_{ci.Id}"; // input name pattern
                var filesForItem = Request.Form.Files.Where(f => string.Equals(f.Name, prefix, StringComparison.OrdinalIgnoreCase)).ToList();
                if (filesForItem.Count > 0)
                {
                    var uploadRoot = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", vm.ChecklistId.ToString(), ci.Id.ToString());
                    Directory.CreateDirectory(uploadRoot);
                    const long maxFileSize = 5L * 1024 * 1024; // 5MB
                    int savedCount = 0;
                    foreach (var file in filesForItem)
                    {
                        if (file.Length == 0 || file.Length > maxFileSize) continue;
                        if (savedCount >= 5) break; // limit 5 per item
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (ext != ".jpg" && ext != ".jpeg" && ext != ".png") continue;
                        var fileName = $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Guid.NewGuid().ToString("N").Substring(0,8)}{ext}";
                        var filePath = Path.Combine(uploadRoot, fileName);
                        using (var stream = System.IO.File.Create(filePath))
                        {
                            await file.CopyToAsync(stream);
                        }
                        var relativePath = $"/uploads/{vm.ChecklistId}/{ci.Id}/{fileName}".Replace("\\", "/");
                        ci.StoreResponse.Images ??= new System.Collections.Generic.List<ResponseImage>();
                        ci.StoreResponse.Images.Add(new ResponseImage { FilePath = relativePath });
                        savedCount++;
                    }
                }
            }
            checklist.Status = "StoreResponded";
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}


