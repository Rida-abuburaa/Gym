using Gym.context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{
    public class PlanController1 : Controller
    {
        private GymDbcontext context = new GymDbcontext();
        public IActionResult IndexTest()
        {
            return View();
        }
   
    public async Task<IActionResult> Index()
        {
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }
    
    }
}
