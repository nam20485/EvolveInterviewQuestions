using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingStructures
{
    // can park any type of vehicle of any weight
    public class ParkingLot : ParkingStructure
    {
        public ParkingLot(int fullSizeSpaceCapacity)
            : base(fullSizeSpaceCapacity)
        {
        }

        // park any kind of vehicle as long as the lot isn't full
        public override bool Park(Vehicle vehicle)
        {
            if (FullSizeVehicles.Count < FullSizeSpaceCapacity)
            {
                FullSizeVehicles.Add(vehicle);
                return true;
            }

            return false;
        }   
    }
}
