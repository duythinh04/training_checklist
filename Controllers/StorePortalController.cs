using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace training_checklist.Controllers
{
    [Authorize(Roles = "Store")]
    public class StorePortalController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}



