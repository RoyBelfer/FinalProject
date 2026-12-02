using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GoalsList : List<Goal>
    {
        public GoalsList() { }
        public GoalsList(IEnumerable<Goal> list) : base(list) { }
        public GoalsList(IEnumerable<BaseEntity> list) : base(list.Cast<Goal>().ToList()) { }
    }
}