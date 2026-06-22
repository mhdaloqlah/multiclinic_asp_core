namespace Clinic.Models
{
    public class CheckboxRights
    {
        public int Id { get; set; }
        public string LabelName { get; set; }
        public bool IsCheckedAdd { get; set; }
        public bool IsCheckedView { get; set; }
        public bool IsCheckedEdit{ get; set; }
        public bool IsCheckedDelete { get; set; }



    }
}
