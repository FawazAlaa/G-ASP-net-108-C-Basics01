using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace Main
{
    public abstract partial class Shipment
    {
        public string TrackingStatus { get; protected set; } = "Ready";

        public string GetTrackingStatus()
        {
            if (TrackingStatus == "Delivered")
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }

            if (TrackingStatus == "Out For Delivery")
            {
                return $"Shipment {TrackingCode} is Out for Delivery.";
            }

            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                Console.WriteLine("Invalid tracking status");
                return;
            }

            newStatus = newStatus.Trim();

            if (TrackingStatus == newStatus)
            {
                return;
            }

            TrackingStatus = newStatus;

            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
