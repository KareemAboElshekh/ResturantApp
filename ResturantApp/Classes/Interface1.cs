using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResturantApp.Classes
{
    public interface Interface1<t> where t : class
    {
        public List<t> GetAll();
        public t GetById(int id);
        public bool Add(t enitty);
        public bool Edit(t enitty);
        public bool Delete(int id);
    }
}
