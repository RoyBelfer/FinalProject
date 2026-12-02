using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class FoodLogList : List<FoodLog>
    {
        public FoodLogList() { }
        public FoodLogList(IEnumerable<FoodLog> list) : base(list) { }
        public FoodLogList(IEnumerable<BaseEntity> list) : base(list.Cast<FoodLog>().ToList()) { }

        public FoodLogList GetByUserAndDate(User user, System.DateTime date) =>
            new FoodLogList(this.Where(l => l.User.Id == user.Id && l.LogDate.Date == date.Date));

        public double TotalCalories() => this.Sum(l => l.Calories);
        public double TotalProtein() => this.Sum(l => l.Protein);
        public double TotalCarbs() => this.Sum(l => l.Carbs);
        public double TotalFat() => this.Sum(l => l.Fat);
    }
}
