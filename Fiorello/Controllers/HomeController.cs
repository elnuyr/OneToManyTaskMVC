using System.Diagnostics;
using Fiorello.Data;
using Fiorello.Models;
using Fiorello.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fiorello.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;

        }


        public IActionResult Index()
        {
            List<Slider> sliders = _context.Sliders.ToList();
            SliderInfo sliderInfo = _context.SliderInfos.FirstOrDefault();
            List<Blog> blogs = _context.Blogs.Include(m => m.BlogImages).ToList();

            HomeVM model = new HomeVM
            {
                Sliders = sliders,
                SliderInfo = sliderInfo,
                Blogs = blogs
            };



            return View(model);
        }

       
    }
}
