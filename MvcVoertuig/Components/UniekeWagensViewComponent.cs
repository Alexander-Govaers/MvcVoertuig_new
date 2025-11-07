using Microsoft.AspNetCore.Mvc;
using MvcVoertuig.Data;

namespace MvcVoertuig.Components
{
    public class UniekeWagensViewComponent : ViewComponent
    {
        AppDbContext _context;

        public UniekeWagensViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Envoke()
        {
            return View();
        }
    }
}
