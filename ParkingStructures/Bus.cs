using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingStructures
{
    public class Bus : Vehicle
    {
        public Bus(string makeAndModel, double length, double weight, int maxNumberOfPassengers)
            : base(makeAndModel, 6, length, weight, maxNumberOfPassengers)
        {
        }
    }
}
