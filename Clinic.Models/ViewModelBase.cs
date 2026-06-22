namespace Clinic.Models
{
    public abstract class ViewModelBase
    {
        public static int ID { get; set; } = 0;
        public static string Name { get; set; }
        public static string photo { get; set; }
        public static int clinicID { get; set; }
        public static string clinicName { get; set; }
    }

    public class HomeViewModel : ViewModelBase
    {
    }
}
