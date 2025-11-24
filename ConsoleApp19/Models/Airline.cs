using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.Models
{
    public class Airline
    {
        public int AirlineId { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string Address { get; set; }

        // Navigation properties
        public ICollection<Phone> Phones { get; set; }
        public ICollection<Aircraft> Aircrafts { get; set; }
        public ICollection<Employee> Employees { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
    }
}
