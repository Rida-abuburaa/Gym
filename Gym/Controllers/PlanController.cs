using Gym.context;
using Gym.Entities;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Gym.ViewModels;
using Gym.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Gym.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepositeris planRepo;
        private readonly IMemberShipRepository memberShipRepo;

        public PlanController(IPlanRepositeris planRepo , IMemberShipRepository memberShipRepo)
        {
            this.planRepo = planRepo;
            this.memberShipRepo = memberShipRepo;
        }


        public async Task<IActionResult> Index()
        {
            var Plans = await planRepo.GetAllAsync();
            var PlanVM = Plans.Select(p => new PlanViewModel(){
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return View(PlanVM);
        }

        #region Edit Action
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                  return RedirectToAction (nameof(Index));
            }

            var HasMemberShip = await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now , ct );
            if (HasMemberShip)
            {
                return RedirectToAction(nameof(Index));
            }

            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };

            return View (PlanVM);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan , CancellationToken ct)
        {
            var planDB = await planRepo.GetByIdAsync(id);
            if (planDB == null || !planDB.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var HasMemberShip = await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShip)
            {
                return RedirectToAction(nameof(Index));
            }
            //ready to update
            //manual mapping 
            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;


            //
           var result = await planRepo.updateAsync(ct);
            if(result > 0)
            {
                //sucsses method 
                return RedirectToAction(nameof(Index));

            }
            //model error 
            ModelState.AddModelError(string.Empty, "Faild to update plan please try again letter !!!");
            return View (plan);

        }



        #endregion



    }
}
