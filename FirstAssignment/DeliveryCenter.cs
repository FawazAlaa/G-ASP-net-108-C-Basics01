using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    public class DeliveryCenter
    {
        public string Name { get; set; } = "";
        public Driver? Driver { get; set; }
        private Shipment?[] shipments = new Shipment?[20];

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                {
                    return null;
                }

                return shipments[index];
            }

            set
            {
                if (index < 0 || index >= shipments.Length)
                {
                    return;
                }

                shipments[index] = value;
            }
        }
        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (Shipment? shipment in shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }

                return null;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                }
            }
        }
        public void PrintTrackingStatuses()
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
    }

}
