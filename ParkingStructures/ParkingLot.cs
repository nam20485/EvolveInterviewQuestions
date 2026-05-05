using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingStructures
{
    public class ParkingLot : ParkingStructure
    {
        public ParkingLot(int fullSizeSpaceCapacity)
            : base(fullSizeSpaceCapacity)
        {
        }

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
