using AutoMapper;
using GymManagementBLL.BusinessServices.Implementation;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.View_Models.MembershipsVms;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{

    public class MemberShipService : IMemberShipService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public MemberShipService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public bool CreateMembership(CreateMembershipViewModel model)
        {
            if (!IsMemberExists(model.MemberId) || !IsPlanExists(model.PlanId) || HasActiveMembership(model.MemberId))
                return false;

            var membershipRepo = unitOfWork.GetRepository<MemberShip>();

            var membershipToCreate = mapper.Map<MemberShip>(model);

            var plan = unitOfWork.GetRepository<Plan>().GetById(model.PlanId);
            
            // BUSSINESS RULE #5: When a membership is created, its EndDate
            // is automatically calculated based on the plan duration.
            membershipToCreate.EndDate = DateTime.UtcNow.AddDays(plan!.DurationDays);

            membershipRepo.Add(membershipToCreate);

            return unitOfWork.SaveChanges() > 0;
        }

        // BUSSINESS RULE #7: Cancellation Delete Memberships For Member On This Plan 
        // BUSSINESS RULE #8: A membership can only be deleted if it is Active.
        public bool DeleteMembership(int MemberId)
        {
            var membershipRepo = unitOfWork.MembershipRepository;
            var membershipToDelete = membershipRepo.GetFirstOrDefault(m => m.MemberId == MemberId && m.Status == "Active");

            if (membershipToDelete is null)
                return false;

            membershipRepo.Delete(membershipToDelete);
            return unitOfWork.SaveChanges() > 0;
        }


        public IEnumerable<MembershipViewModel> GetAllMemberShips()
        {
            var memberships = unitOfWork.MembershipRepository.GetAllMembershipsWithMembersAndPlans(x => x.Status == "Active");

            return mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

        }

        public IEnumerable<MemberSelectListViewModel> GetMembersForDropDown()
        {
            var Members = unitOfWork.GetRepository<Member>().GetAll();

            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(Members);
        }

        public IEnumerable<PlanSelectListViewModel> GetPlansForDropDown()
        {
            var Plans = unitOfWork.GetRepository<Plan>().GetAll(X => X.IsActive == true);
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(Plans);
        }






        #region Helper methods


        private bool IsMemberExists(int memberId)
            => unitOfWork.GetRepository<Member>().GetById(memberId) is not null;

        private bool IsPlanExists(int planId)
            => unitOfWork.GetRepository<Plan>().GetById(planId) is not null;
        private bool HasActiveMembership(int memberId)
        => unitOfWork.MembershipRepository.GetAllMembershipsWithMembersAndPlans(m => m.Status == "Active" && m.MemberId == memberId).Any();

        #endregion
    }
}
