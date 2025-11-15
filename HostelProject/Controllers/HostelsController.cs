using DataAccessObj;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace HostelProject.Controllers
{
    
    public class HostelsController : Controller
    {
        
        
        private readonly HostelProjectContext _context;
        public HostelsController()
        {
            _context = new HostelProjectContext();
        }

        public IActionResult Index()
        {
            var Hostellist = _context.Hostels.ToList();
            return View(Hostellist);
        }
        public IActionResult Details(int id)
        {
            var hostel = _context.Hostels.FirstOrDefault(h => h.HostelId == id);

            if (hostel == null)
            {
                return NotFound();
            }

            return View(hostel);
        }
    }
}
