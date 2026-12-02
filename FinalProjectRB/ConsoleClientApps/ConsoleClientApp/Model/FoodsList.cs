using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class FoodsList : List<Food>
    {
        public FoodsList() { }
        public FoodsList(IEnumerable<Food> list) : base(list) { }
        public FoodsList(IEnumerable<BaseEntity> list) : base(list.Cast<Food>().ToList()) { }

        public FoodsList OrderByCalories() => new FoodsList(this.OrderBy(f => f.Calories));
        public FoodsList OrderByProtein() => new FoodsList(this.OrderByDescending(f => f.Protein));
    }
}