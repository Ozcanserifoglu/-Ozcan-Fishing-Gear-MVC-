using denemeyeri.Migrations;
using denemeyeri.Models;
using denemeyeri.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace denemeyeri.Controllers
{
    public class HomeController : Controller
    {
        private readonly UygulamaDbContext _uygulamaDbContext;

        public HomeController(UygulamaDbContext context)
        {
            _uygulamaDbContext = context;
        }


        public IActionResult Index()
        {
            List<Products> products = _uygulamaDbContext.Products.ToList();
            var randomProducts = _uygulamaDbContext.Products
        .Where(p => p.ImageUrl != null) 
        .OrderBy(r => Guid.NewGuid())   
        .Take(5)                        
        .ToList();

            return View(randomProducts);
            
        }
       

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Rods()
        {
            
            var kamislar = _uygulamaDbContext.Products
                                             .Where(p => p.Type == "Rod")
                                             .ToList();

            return View(kamislar);
        }

        public IActionResult Reels()
        {
           
            var makineler = _uygulamaDbContext.Products
                                              .Where(p => p.Type == "Reel")
                                              .ToList();

            return View(makineler);
        }
        public IActionResult Lines()
        {
            var misinalar = _uygulamaDbContext.Products
                                              .Where(p => p.Type == "Line")
                                              .ToList();

            return View(misinalar);
        }
        public IActionResult Baits()
        {
            return View();
        }
        public IActionResult Lures()
        {
            return View();
        }
        public IActionResult Listele()
        {
            // SQL'deki Products tablosundaki her şeyi listeye al ve View'a gönder
            var veriler = _uygulamaDbContext.Products.ToList();
            return View(veriler);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
