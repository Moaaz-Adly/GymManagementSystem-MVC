using GymManagementBLL.BusinessServices.Implementation;
using GymManagementBLL.View_Models.MembershipsVms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    public interface IMemberShipService
    {

        IEnumerable<MembershipViewModel> GetAllMemberShips();

        IEnumerable<PlanSelectListViewModel> GetPlansForDropDown();
        IEnumerable<MemberSelectListViewModel> GetMembersForDropDown();

        bool CreateMembership(CreateMembershipViewModel createMembership);

        bool DeleteMembership(int MemberId);






    }
}
