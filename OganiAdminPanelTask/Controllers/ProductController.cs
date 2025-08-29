using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OganiAdminPanelTask.DataContext;
using OganiAdminPanelTask.Models;

namespace OganiAdminPanelTask.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _dbContext;

        public ProductController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _dbContext.Products.Include(x => x.Category)
                         .Include(x => x.ProductImages)
                         .FirstOrDefaultAsync(x => x.Id == id);

            if(product == null) 
                return NotFound();

            var productViewModel = new ProductViewModel
            {
                Product = product
            };

            return View(productViewModel);
        }
    }
}
