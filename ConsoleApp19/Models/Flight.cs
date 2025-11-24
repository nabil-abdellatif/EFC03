using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.Models
{
    
        public class Flight
        {
            public int FlightId { get; set; }
            public int RouteId { get; set; }
            public int AircraftId { get; set; }
            public decimal Duration { get; set; } // in hours
            public decimal Price { get; set; } // in LE
            public DateTime DepartureTime { get; set; }
            public DateTime ArrivalTime { get; set; }

            // Navigation properties
            public Route Route { get; set; }
            public Aircraft Aircraft { get; set; }
        }
    
}
