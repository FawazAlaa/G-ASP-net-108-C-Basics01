using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintCommonDetails();
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";


        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }

        public class ExpressShipment : Shipment, ITrackable, IInsurable
        {
        private decimal _extraFee;
            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                this.ExtraFee = extraFee;
            }
            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} is Out for Delivery.";
            }
            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.08m;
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
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintCommonDetails();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
        {
        private decimal _customsFee;
        private string _destinationCountry;
            public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                this.CustomsFee = customsFee;
                this.DestinationCountry = destinationCountry;
            }
            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }
            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.12m;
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
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintCommonDetails();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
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

    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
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
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
                }
            }
            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }
            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.05m;
            }
            public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            base.PrintCommonDetails();
        }
    }
}
