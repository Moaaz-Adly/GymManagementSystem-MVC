using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.View_Models.MembershipsVms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementPL.Controllers
{
    [Authorize]
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            this.memberShipService = memberShipService;
        }
        public ActionResult Index()
        {
            var Model = memberShipService.GetAllMemberShips();

            return View(Model);
        }

        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateMembershipViewModel model)
        {
            if (ModelState.IsValid)
            {

                var result = memberShipService.CreateMembership(model);

                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMessage"] = "Membership can not be created";
                    return RedirectToAction("Index");

                }

            }

            TempData["ErrorMessage"] = "Creation failed, Check the data";
            LoadDropdowns();
            return View(model);
        }

        public IActionResult Cancel(int id)
        {
            var result = memberShipService.DeleteMembership(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Membership deleted successfully";
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = "Membership can not be deleted";
            return RedirectToAction("Index");


        }


        #region Helper Method

        public void LoadDropdowns()
        {
            var members = memberShipService.GetMembersForDropDown();
            var plans = memberShipService.GetPlansForDropDown();

            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.Plans = new SelectList(plans, "Id", "Name");

        }

        #endregion



    }
}
