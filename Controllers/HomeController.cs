using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellingPractice.Data;
using SellingPractice.HomeVM;
using SellingPractice.Models;

namespace SellingPractice.Controllers
{
    public class HomeController : Controller
    {
        private SellingDbContext _context { get; }
        public HomeController(SellingDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Product>products = _context.Products.Where(p=>!p.IsDeleted)
                .Include(c=>c.Category).Include(pi=>pi.ProductImages).ToList();
            List<Category>categories = _context.Categories.Where(c=>!c.IsDeleted).ToList();
            HomeViewModel homeVm= new HomeViewModel
            {
                Products=products,
                Categories=categories
            };
            return View(homeVm);
        }
    }
}
