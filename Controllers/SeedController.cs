using Microsoft.AspNetCore.Mvc;
using training_checklist.Models;
using System.Linq;

namespace training_checklist.Controllers
{
    public class SeedController : Controller
    {
        private readonly ApplicationDbContext _db;
        public SeedController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            if (!_db.Users.Any())
            {
                _db.Users.Add(new User { Username = "auditor", PasswordHash = "123", Role = "Auditor" });
                _db.Users.Add(new User { Username = "store", PasswordHash = "123", Role = "Store" });
            }

            if (!_db.Stores.Any())
            {
                _db.Stores.Add(new Store { Name = "Cửa hàng A", Code = "CH-A" });
                _db.Stores.Add(new Store { Name = "Cửa hàng B", Code = "CH-B" });
            }

            if (!_db.Questions.Any())
            {
                _db.Questions.Add(new Question { Text = "Phần sân trước của cửa hàng như thế nào?", IsActive = true });
                _db.Questions.Add(new Question { Text = "Khu vực trưng bày có gọn gàng sạch sẽ không?", IsActive = true });
            }

            _db.SaveChanges();

            return Content("Seeded.");
        }
    }
}



