using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.Models
{
    public class Aircraft
    {
        public int AircraftId { get; set; }
        public string Model { get; set; }
        public int Capacity { get; set; }
        public int AirlineId { get; set; }

        // Navigation properties
        public Airline Airline { get; set; }
        public ICollection<Flight> Flights { get; set; }
    }
}
