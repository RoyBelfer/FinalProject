using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class UserAllergiesList : List<UserAllergy>
    {
        public UserAllergiesList() { }
        public UserAllergiesList(IEnumerable<UserAllergy> list) : base(list) { }
        public UserAllergiesList(IEnumerable<BaseEntity> list) : base(list.Cast<UserAllergy>().ToList()) { }

        public UserAllergiesList GetByUser(User user) =>
            new UserAllergiesList(this.Where(ua => ua.User.Id == user.Id));
    }
}