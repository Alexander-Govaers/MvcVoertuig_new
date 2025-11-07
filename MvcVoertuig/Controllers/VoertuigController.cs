using Microsoft.AspNetCore.Mvc;
using MvcVoertuig.Data;

namespace MvcVoertuig.Controllers
{
    public class VoertuigController : Controller
    {
        AppDbContext _context;


        public VoertuigController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}
