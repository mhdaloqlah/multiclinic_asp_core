using Clinic.Models;

namespace Clinic.DataAccess.Repository.IRepository
{
    public interface IRightRepository : IRepository<Rights>
    {
        public void addRights(int clinicId, int designationId);
        public IReadOnlyList<CheckboxRights> GetRights(int designationId);
        public void changeRight(List<CheckboxRights> checkboxViewModel);
        public void addAdminRights(int clinicId, int designationId);

    }
}
