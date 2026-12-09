using C__OOP1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session02
{
    internal class InternationalShipment:Shipment
    {

        private string _destinationCountry;
        private decimal _customsFee;
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if(value>=0)
                    _customsFee = value;
            }
        }
        public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination,string dcountry,decimal cfee) :base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = "Unknown";
            _customsFee = 0m;
            DestinationCountry=dcountry;
            CustomsFee=cfee;
        }
        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5) + CustomsFee;
    }
}
