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
        //This is what we have taken in the course but for true override we have to use something that is not in the course yet which is
        //the override keyword and we have to make the EstimatedCost property in the Shipment class virtual
        //and then we can override it here in the ExpressShipment class
        //public  decimal OverrideEstimatedCost
        //{
        //    get
        //    {
        //        return base.EstimatedCost + ExtraFee;
        //    }
        //}
        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + ExtraFee;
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
                return base.EstimatedCost + CustomsFee;
            }
        }


    }

}
