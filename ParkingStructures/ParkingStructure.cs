using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingStructures 
{
    public abstract class ParkingStructure
    {
        protected ParkingStructure(int fullSizeSpaceCapacity)
        {
            FullSizeSpaceCapacity = fullSizeSpaceCapacity;
        }

        public int FullSizeSpaceCapacity { get; }
        public List<Vehicle> FullSizeVehicles { get; set; } = [];


        public abstract bool Park(Vehicle vehicle);        
    
    }
}
