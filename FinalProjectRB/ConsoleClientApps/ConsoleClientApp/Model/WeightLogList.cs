using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WeightLogList : List<WeightLog>
    {
        public WeightLogList() { }
        public WeightLogList(IEnumerable<WeightLog> list) : base(list) { }
        public WeightLogList(IEnumerable<BaseEntity> list) : base(list.Cast<WeightLog>().ToList()) { }

        public WeightLogList GetByUser(User user) =>
            new WeightLogList(this.Where(w => w.User.Id == user.Id).OrderBy(w => w.LogDate));

        public double WeightChange() => Count > 0 ? this.Last().Weight - this.First().Weight : 0;
    }
}