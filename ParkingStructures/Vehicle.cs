using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingStructures
{
    public abstract class Vehicle
    {
        protected Vehicle(
            string makeAndModel,
            int numberOfWheels,
            double length,
            double weight,
            int maxNumberOfPassengers)
        {
            MakeAndModel = makeAndModel;
            NumberOfWheels = numberOfWheels;
            Length = length;
            Weight = weight;
            MaxNumberOfPassengers = maxNumberOfPassengers;
        }

        public string MakeAndModel { get; }
        public int NumberOfWheels { get; }
        public double Length { get; }
        public double Weight { get; }
        public int MaxNumberOfPassengers { get; }
    }
}
