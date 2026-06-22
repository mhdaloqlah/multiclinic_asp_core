using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.Extensions.Logging;


namespace Clinic.DataAccess.Repository
{
    public class RightsRepository : Repository<Rights>, IRightRepository
    {
        public RightsRepository(ClinicDBContext context, ILogger logger) : base(context, logger)
        {
        }


        public IReadOnlyList<CheckboxRights> GetRights(int designationId)
        {
            var rights = context.Rights.ToList().Where(x => x.DesignationId == designationId);

            List<CheckboxRights> lst = new List<CheckboxRights>();
            foreach (var item in rights)
            {
                CheckboxRights checkboxViewModel = new CheckboxRights();
                checkboxViewModel.Id = item.RightId;
                checkboxViewModel.LabelName = item.Screen;
                checkboxViewModel.IsCheckedAdd = item.Add;
                checkboxViewModel.IsCheckedDelete = item.Delete;
                checkboxViewModel.IsCheckedEdit = item.Edit;
                checkboxViewModel.IsCheckedView = item.View;


                lst.Add(checkboxViewModel);
            }
            return lst;
        }

        public void addRights(int clinicId, int designationId)
        {

            List<Rights> lst = new List<Rights>() {
            new Rights()
            {
            Screen = "Departments",


            DesignationId = designationId
        },
            new Rights
            {
            Screen = "Appointments",

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Users",

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Treatments",

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Designations",

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Patients",

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Rooms",

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Services",

            DesignationId = designationId
            }
            };

            context.Rights.AddRange(lst);
            context.SaveChanges();
        }

        public void changeRight(List<CheckboxRights> checkboxViewModel)
        {
            foreach (var item in checkboxViewModel)
            {
                var right = context.Rights.Find(item.Id);
                right.Add = item.IsCheckedAdd;
                right.Edit = item.IsCheckedEdit;
                right.Delete = item.IsCheckedDelete;
                right.View = item.IsCheckedView;
                context.Update(right);
                context.SaveChanges();
            }

        }

        public void addAdminRights(int clinicId, int designationId)
        {
            List<Rights> lst = new List<Rights>() {
            new Rights()
            {
            Screen = "Departments",
            Add = true,
            Delete = true,
            Detail = true,
            Edit = true,
            Print = true,
            Export = true,
            View= true,
            DesignationId = designationId
        },
            new Rights
            {
            Screen = "Appointments",
            Add = true,
            Delete = true,
            Detail = true,
            Edit = true,
            Print = true,
            Export = true,
                        View= true,
            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Users",
            Add = true,
            Delete = true,
            Detail = true,
            Edit = true,
            Print = true,
            Export = true,
                        View= true,

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Treatments",
            Add = true,
            Delete = true,
            Detail = true,
            Edit = true,
            Print = true,
            Export = true,
                        View= true,

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Designations",
            Add = true,
            Delete = true,
            Detail = true,
            Edit = true,
            Print = true,
            Export = true,
                        View= true,

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Patients",
            Add = true,
            Delete = true,
            Detail = true,
            Edit = true,
            Print = true,
            Export = true,
                        View= true,

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Rooms",
            Add = true,
            Delete = true,
            Detail = true,
            Edit = true,
            Print = true,
            Export = true,
                        View= true,

            DesignationId = designationId
            },
            new Rights
            {
            Screen = "Services",
            Add = true,
            Delete = true,
            Detail = true,
            Edit = true,
            Print = true,
            Export = true,
            View= true,

            DesignationId = designationId
            }
            };

            context.Rights.AddRange(lst);
            context.SaveChanges();
        }
    }
}
