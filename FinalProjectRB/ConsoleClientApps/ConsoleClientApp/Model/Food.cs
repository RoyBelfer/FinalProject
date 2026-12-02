using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Food : BaseEntity
    {
        private string name;
        private double calories;
        private double protein;
        private double carbs;
        private double fat;
        public string Name { get => name; set => name = value; }
        public double Calories { get => calories; set => calories = value; }
        public double Protein { get => protein; set => protein = value; }
        public double Carbs { get => carbs; set => carbs = value; }
        public double Fat { get => fat; set => fat = value; }

        public double CaloriesFor(double grams) => Calories * grams / 100;
    }
}
