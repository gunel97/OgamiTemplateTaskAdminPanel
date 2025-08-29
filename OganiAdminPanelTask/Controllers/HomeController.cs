using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OganiAdminPanelTask.DataContext;
using OganiAdminPanelTask.Models;

namespace OganiAdminPanelTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _dbContext;

        public HomeController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task< IActionResult> Index()
        {
            var products = await _dbContext.Products.ToListAsync();
            var categories   = await _dbContext.Categories.ToListAsync();

            var homeViewModel = new HomeViewModel
            {
                Products = products,
                Categories=categories
            };

            return View(homeViewModel);
        }

    }
}
