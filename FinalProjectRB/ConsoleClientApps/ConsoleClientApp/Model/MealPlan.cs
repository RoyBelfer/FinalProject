using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Model
{
    public class MealPlan : BaseEntity
    {
        private User user;
        private string name;
        private DateTime startDate;
        private int dailyCalories;
        public User User { get => user; set => user = value; }
        public string Name { get => name; set => name = value; }
        public DateTime StartDate { get => startDate; set => startDate = value; }
        public int DailyCalories { get => dailyCalories; set => dailyCalories = value; }
    }
}
