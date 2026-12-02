using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Recipe : BaseEntity
    {
        private string name;
        private string instructions;
        private Goal goal;
        public string Name { get => name; set => name = value; }
        public string Instructions { get => instructions; set => instructions = value; }
        public Goal Goal { get => goal; set => goal = value; }
    }
}