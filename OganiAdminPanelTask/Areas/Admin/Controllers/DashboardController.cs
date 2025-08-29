using Microsoft.AspNetCore.Mvc;

namespace OganiAdminPanelTask.Areas.Admin.Controllers
{
    public class DashboardController : AdminController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
