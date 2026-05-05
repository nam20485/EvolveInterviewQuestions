using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingStructures
{
    // base class for all parking structure subtypes
    public abstract class ParkingStructure
    {
        protected ParkingStructure(int fullSizeSpaceCapacity)
        {
            FullSizeSpaceCapacity = fullSizeSpaceCapacity;
        }

        // maximum number of full-size vehicles that can park
        public int FullSizeSpaceCapacity { get; }

        // currently-parked full-size vehicles
        public List<Vehicle> FullSizeVehicles { get; set; } = [];


        // attempt to park a vehicle of any type
        // returns true if vehicle was able to park in the structure,
        // false if there are no spaces available for its specific characteristics (type, weight, etc.)
        public abstract bool Park(Vehicle vehicle);        
    
    }
}
