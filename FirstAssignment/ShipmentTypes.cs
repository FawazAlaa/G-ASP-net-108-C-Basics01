using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
        }

    
    }

    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.ExtraFee = extraFee;
        }
        public decimal ExtraFee
        {
            get
            {
                return _extraFee;
            }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Invalid Extra Fee");
                    return;
                }
                _extraFee = value;
            }

        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }

        public override decimal EstimatedCost
        {
            get
            {
                return this.DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }
    }

    public class InternationalShipment : Shipment
    {
        private decimal _customsFee;
        private string _destinationCountry;
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.CustomsFee = customsFee;
            this.DestinationCountry = destinationCountry;
        }
        public decimal CustomsFee
        {
            get
            {
                return _customsFee;
            }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Invalid Customs Fee");
                    return;
                }
                _customsFee = value;
            }
        }
        public string DestinationCountry
        {
            get
            {
                return _destinationCountry;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Invalid Destination Country");
                    return;
                }
                _destinationCountry = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return this.DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
        }
    }


    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal customsFee,
            string destinationCountry)
            : base(trackingCode, description, weight, deliveryFee,
                   destination, customsFee, destinationCountry)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report");
            base.GenerateCustomsReport();
        }
    }

    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
        }
    }
}
