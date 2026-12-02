using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class MealPlansList : List<MealPlan>
    {
        public MealPlansList() { }
        public MealPlansList(IEnumerable<MealPlan> list) : base(list) { }
        public MealPlansList(IEnumerable<BaseEntity> list) : base(list.Cast<MealPlan>().ToList()) { }

        public MealPlansList GetByUser(User user) =>
            new MealPlansList(this.Where(m => m.User.Id == user.Id));
    }
}