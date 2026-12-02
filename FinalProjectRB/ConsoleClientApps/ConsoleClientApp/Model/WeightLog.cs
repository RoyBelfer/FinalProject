using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Model
{
    public class WeightLog : BaseEntity
    {
        private User user;
        private double weight;
        private DateTime logDate;
        public User User { get => user; set => user = value; }
        public double Weight { get => weight; set => weight = value; }
        public DateTime LogDate { get => logDate; set => logDate = value; }
    }
}