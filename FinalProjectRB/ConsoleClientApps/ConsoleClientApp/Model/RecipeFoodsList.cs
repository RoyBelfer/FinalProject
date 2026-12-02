using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RecipeFoodsList : List<RecipeFood>
    {
        public RecipeFoodsList() { }
        public RecipeFoodsList(IEnumerable<RecipeFood> list) : base(list) { }
        public RecipeFoodsList(IEnumerable<BaseEntity> list) : base(list.Cast<RecipeFood>().ToList()) { }

        public RecipeFoodsList GetByRecipe(Recipe recipe) =>
            new RecipeFoodsList(this.Where(rf => rf.Recipe.Id == recipe.Id));
        public double TotalCalories() => this.Sum(rf => rf.Calories);
    }
}
