using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using Data;

namespace Business
{
    public class BCustomers
    {
        public void Create(Customers customer)
        {
            var data = new DCustomers();
            data.Create(customer);
        }

        public List<Customers> Read()
        {
            var data = new DCustomers();
            return data.Read();
        }

        public void Update(Customers customer)
        {
            var data = new DCustomers();
            data.Update(customer);
        }

        public void Delete(Customers customer)
        {
            var data = new DCustomers();
            data.Delete(customer);
        }
    }
}
