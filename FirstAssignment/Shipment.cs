using System;
using System.Collections.Generic;
using System.Text;
using Main;

namespace Main
{
    public abstract partial class Shipment : ITrackable

    {
        // Private fields
        private string _trackingCode = "";
        private string _description = "";
        private decimal _weight;
        private decimal _deliveryFee;

        private static int TotalShipmentsCreated;
        // Public properties
        public string TrackingCode
        {
            get
            {
                return _trackingCode;
            }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Invalid Tracking Code");
                    return;
                }

                _trackingCode = value;
            }
        }

        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Invalid Description");
                    return;
                }

                _description = value;
            }
        }

        public decimal Weight
        {
            get
            {
                return _weight;
            }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Invalid Weight");
                    return;
                }

                _weight = value;
            }
        }

        public virtual decimal DeliveryFee
        {
            get
            {
                return _deliveryFee;
            }
            protected internal set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Invalid Delivery Fee");
                    return;
                }

                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; private set; }
        public abstract decimal EstimatedCost { get; }


        public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50m,
            new DeliveryAddress("Alexandria", "2034", 4))
        {
        }
        static Shipment()
        {
            TotalShipmentsCreated = 0;

            Console.WriteLine("Shipment System Initialized");
        }
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                Console.WriteLine("Invalid tracking code");

            if (string.IsNullOrWhiteSpace(description))
                Console.WriteLine("Invalid description");

            if (weight <= 0)
                Console.WriteLine("Invalid weight");

            if (deliveryFee <= 0)
                Console.WriteLine("Invalid delivery fee");

            this.TrackingCode = trackingCode;
            this.Description = description;
            this.Weight = weight;
            this.DeliveryFee = deliveryFee;
            this.Destination = destination;
            TotalShipmentsCreated++;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                this.DeliveryFee = newFee;
            }
            else
            {
                Console.WriteLine("Invalid delivery fee");
            }
        }
        public abstract void PrintShipment();
        protected void PrintCommonDetails()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }
        public decimal UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (packingWeight > 0)
            {
                this.Weight = newWeight + packingWeight;
            }
            else
            {
                Console.WriteLine("Invalid weight");
            }
            return this.Weight;
        }
        public Shipment DeepCopy()
        {
            Shipment copy = ShallowCopy();

            copy.Destination = new DeliveryAddress(
                this.Destination.city,
                this.Destination.street,
                this.Destination.BuildingNumber
            );

            return copy;
        }
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();

            TotalShipmentsCreated++;

            return copy;
        }
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }

}
