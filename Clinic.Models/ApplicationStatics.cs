

namespace Clinic.Models
{
    public class ApplicationStatics
    {

		public static List<string> Times()
		{

			List<string> lst = new List<string>();
            int x = 0;
            for (int i = 9; i < 21; i++)
            {
                if (i<10)
                {
					lst.Add("0"+i + ".00");
					lst.Add("0"+i + ".15");
					lst.Add("0"+i + ".30");
					lst.Add("0"+i + ".45");
				}
                else
                {

					lst.Add(i + ".00");
					lst.Add(i + ".15");
					lst.Add(i + ".30");
					lst.Add(i + ".45");
				}
               
            }
			
			return lst;
		}

		public static List<string> TimesTo()
		{

			List<string> lst = new List<string>();
			int x = 0;
			for (int i = 9; i < 21; i++)
			{
               
				if (i < 10)
				{
                    if (i==9)
                    {
						lst.Add("0" + i + ".15");
						lst.Add("0" + i + ".30");
						lst.Add("0" + i + ".45");
					}
                    else
                    {
						lst.Add("0" + i + ".00");
						lst.Add("0" + i + ".15");
						lst.Add("0" + i + ".30");
						lst.Add("0" + i + ".45");
					}
					
				}
				else
				{
                    
					lst.Add(i + ".00");
					lst.Add(i + ".15");
					lst.Add(i + ".30");
					lst.Add(i + ".45");
				}

			}

			return lst;
		}

		public static List<string> AppointmentMinutes()
		{

			List<string> lst = new List<string>();
			lst.Add("15 Min");
			lst.Add("30 Min");
			lst.Add("45 Min");
			lst.Add("60 Min");
			return lst;
		}

		public static List<string> InOutList(){

            List<string> lst = new List<string>();
            lst.Add("Out Patient");
            lst.Add("In Patient");
            lst.Add("Emergency");
            lst.Add("Preadmit");
            lst.Add("Recurring Patient");
            return lst;
        }

        public static List<string> AppointmentType()
        {
            List<string> lst = new List<string>();
            lst.Add("First Time");
            lst.Add("Follow Up");
            lst.Add("Repeat");
           
            return lst;
        }

        public static List<string> EmergencyType()
        {
            List<string> lst = new List<string>();
            lst.Add("Yes");
            lst.Add("No");

            return lst;
        }

        public static List<string> AppointmentStatus()
        {
            List<string> lst = new List<string>();
            lst.Add("Booked");
            lst.Add("Confirmed");
            lst.Add("Cancelled");
            lst.Add("Arrived");
            lst.Add("Invoiced");
            lst.Add("Call Back");
            lst.Add("No Answer");
            lst.Add("No Show");
            lst.Add("No Doctor");
            lst.Add("With Doctor");
            lst.Add("Deleted");
            lst.Add("Nurse Station");
            lst.Add("Nurse Completed");
            lst.Add("Consaltation Completed");
            lst.Add("In Progress");
            lst.Add("Getting");
            lst.Add("Prior Request");
            return lst;
        }
    }
}
