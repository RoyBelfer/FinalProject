using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UsersList : List<User>
    {
        public UsersList() { }
        public UsersList(IEnumerable<User> list) : base(list) { }
        public UsersList(IEnumerable<BaseEntity> list) : base(list.Cast<User>().ToList()) { }

        public User GetByEmail(string email) => this.FirstOrDefault(u => u.Email == email);
        public UsersList GetByGoal(Goal goal) => new UsersList(this.Where(u => u.Goal.Id == goal.Id));
    }
}