namespace GymManagementBLL.View_Models.MembershipsVms
{
    public class MembershipViewModel
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; } = null!;
        public string PlanName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
