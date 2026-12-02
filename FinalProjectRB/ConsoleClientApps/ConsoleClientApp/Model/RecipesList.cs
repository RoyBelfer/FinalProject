using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RecipesList : List<Recipe>
    {
        public RecipesList() { }
        public RecipesList(IEnumerable<Recipe> list) : base(list) { }
        public RecipesList(IEnumerable<BaseEntity> list) : base(list.Cast<Recipe>().ToList()) { }

        public RecipesList GetByGoal(Goal goal) =>
            new RecipesList(this.Where(r => r.Goal.Id == goal.Id));
    }
}
