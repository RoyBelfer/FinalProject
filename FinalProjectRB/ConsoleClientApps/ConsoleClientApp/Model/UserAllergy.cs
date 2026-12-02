using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserAllergy : BaseEntity
    {
        private User user;
        private Allergy allergy;
        public User User { get => user; set => user = value; }
        public Allergy Allergy { get => allergy; set => allergy = value; }
    }
}