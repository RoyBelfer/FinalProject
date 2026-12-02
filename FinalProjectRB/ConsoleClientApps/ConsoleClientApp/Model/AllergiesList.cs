using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


   namespace Model
    {
        public class AllergiesList : List<Allergy>
        {
            public AllergiesList() { }
            public AllergiesList(IEnumerable<Allergy> list) : base(list) { }
            public AllergiesList(IEnumerable<BaseEntity> list) : base(list.Cast<Allergy>().ToList()) { }
        }
    }
