using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace training_checklist.Controllers
{
    [Authorize(Roles = "Auditor")]
    public class AuditorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}



