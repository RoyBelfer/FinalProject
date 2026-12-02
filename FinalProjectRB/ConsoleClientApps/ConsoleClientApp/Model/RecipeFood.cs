using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RecipeFood : BaseEntity
    {
        private Recipe recipe;
        private Food food;
        private double grams;
        public Recipe Recipe { get => recipe; set => recipe = value; }
        public Food Food { get => food; set => food = value; }
        public double Grams { get => grams; set => grams = value; }

        public double Calories => Food.CaloriesFor(Grams);
    }
}
