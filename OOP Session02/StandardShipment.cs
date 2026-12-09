using C__OOP1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session02
{
    internal class StandardShipment:Shipment
    {

        public StandardShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination) :
            base(trackingCode,description,weight,deliveryFee,destination)
        {
            
        }
    }
}
