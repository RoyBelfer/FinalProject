using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class User : BaseEntity
    {
        private string fname;
        private string lname;
        private string email;
        private string password;
        private DateTime birthday;
        private string gender;
        private double height;
        private double weight;
        private Goal goal;   // הכלה של אובייקט במקום מפתח זר
        public string Fname { get => fname; set => fname = value; }
        public string Lname { get => lname; set => lname = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public DateTime Birthday { get => birthday; set => birthday = value; }
        public string Gender { get => gender; set => gender = value; }
        public double Height { get => height; set => height = value; }
        public double Weight { get => weight; set => weight = value; }
        public Goal Goal { get => goal; set => goal = value; }

        // מאפיינים חישוביים (ללא עמודה בטבלה)
        public string FullName => $"{Fname} {Lname}";
        public int Age
        {
            get
            {
                int age = DateTime.Now.Year - Birthday.Year;
                if (Birthday.Date > DateTime.Now.AddYears(-age).Date) age--;
                return age;
            }
        }
        public double BMI => Weight / Math.Pow(Height / 100, 2);
    }
}

