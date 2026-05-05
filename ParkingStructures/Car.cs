using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingStructures
{
    public class Car : Vehicle
    {
        public Car(string makeAndModel, double length, double weight, int maxNumberOfPassengers)
            : base(makeAndModel, 4, length, weight, maxNumberOfPassengers)
        {
        }
    }
}
