using C__OOP1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session02
{
    internal class ExpressShipment:Shipment
    {
        private decimal _extraFee;
        public decimal ExtraFee { get { return _extraFee;  }
            set
            { 
                if (value>=0)
                    _extraFee = value;
            }
        }
        public override decimal EstimatedCost => (DeliveryFee + ((decimal)Weight * 5) + ExtraFee) ;
        public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination,decimal extrafee):base(trackingCode, description, weight, deliveryFee, destination)
        {
            _extraFee = 0m;
            ExtraFee = extrafee;

        }
    }
}
