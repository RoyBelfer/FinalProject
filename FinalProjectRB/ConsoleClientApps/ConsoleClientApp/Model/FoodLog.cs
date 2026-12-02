using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class FoodLog : BaseEntity
    {
        private User user;
        private Food food;
        private double grams;
        private DateTime logDate;
        public User User { get => user; set => user = value; }
        public Food Food { get => food; set => food = value; }
        public double Grams { get => grams; set => grams = value; }
        public DateTime LogDate { get => logDate; set => logDate = value; }

        public double Calories => Food.CaloriesFor(Grams);
        public double Protein => Food.Protein * Grams / 100;
        public double Carbs => Food.Carbs * Grams / 100;
        public double Fat => Food.Fat * Grams / 100;
    }
}

