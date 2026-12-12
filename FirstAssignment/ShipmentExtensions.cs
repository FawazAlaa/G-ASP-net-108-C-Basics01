using System;
using System.Collections.Generic;
using System.Text;
using Main;

namespace Main
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment.GetType()
                .Name.Replace("Shipment", "");

            return $"{shipment.TrackingCode} | " +
                   $"{shipmentType} | " +
                   $"{shipment.Weight} KG | " +
                   $"{shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return string.Equals(
                shipment.TrackingStatus,
                "Delivered",
                System.StringComparison.OrdinalIgnoreCase
            );
        }
    }
}
