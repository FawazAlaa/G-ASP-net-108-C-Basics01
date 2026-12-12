using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    public class DeliveryAddress
    {
        public string city;
        public string street;
        public int BuildingNumber;

        public DeliveryAddress(
            string city,
            string street,
            int BuildingNumber)
        {
            this.city = city;
            this.street = street;
            this.BuildingNumber = BuildingNumber;
        }

        public override string ToString()
        {
            return $"FullAddress: {city} {street} {BuildingNumber}";
        }
    }

}
