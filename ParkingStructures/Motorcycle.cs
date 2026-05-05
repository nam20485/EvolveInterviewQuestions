using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingStructures
{
    public class Motorcycle : Vehicle
    {
        public Motorcycle(string makeAndModel, double length, double weight, int maxNumberOfPassengers)
            : base(makeAndModel, 2, length, weight, maxNumberOfPassengers)
        {
        }
    }
}
