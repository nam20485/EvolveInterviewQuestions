using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingStructures 
{
    public class ParkingGarage : ParkingStructure
    {
        public const int CompactVehicleWeightLimit = 1500;
        // can only accommodate cars and motorcycles

        public ParkingGarage(int fullSizeSpaceCapacity, int compactSpaceCapacity)
            : base(fullSizeSpaceCapacity)
        {
            CompactSpaceCapacity = compactSpaceCapacity;
        }

        public int CompactSpaceCapacity { get; }

        public List<Vehicle> CompactSpaceVehicles { get; set; } = [];


        // can only park cars and motorcycles
        // park in a compact spot if weight < CompactVehicleWeightLimit,
        // otherwise attempt to park in a full-size spot
        public override bool Park(Vehicle v)
        {
            if (v is Car || v is Motorcycle)
            {
                if (v.Weight < CompactVehicleWeightLimit)
                {
                    if (CompactSpaceVehicles.Count < CompactSpaceCapacity)
                    {
                        CompactSpaceVehicles.Add(v);
                        return true;
                    }
                }

                if (FullSizeVehicles.Count < FullSizeSpaceCapacity)
                {
                    FullSizeVehicles.Add(v);
                    return true;
                }
            }
            
            return false;
        }
        
    }
}
