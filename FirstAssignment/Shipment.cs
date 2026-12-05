using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    public class Shipment

    {
        // Private fields
        private string _trackingCode = "";
        private string _description = "";
        private decimal _weight;
        private decimal _deliveryFee;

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

        public DeliveryAddress Destination;
        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }


        public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50m,
            new DeliveryAddress("Alexandria", "2034", 4))
        {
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
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }
        public decimal UpdateWeight(decimal newWeight,decimal packingWeight)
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
    }

    }
