using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.Models
{
    public class Route
    {
        public int RouteId { get; set; }
        public string FromCity { get; set; }
        public string ToCity { get; set; }
        public string Classification { get; set; }
        public int Distance { get; set; } // in km

        // Navigation property
        public ICollection<Flight> Flights { get; set; }
    }
}
