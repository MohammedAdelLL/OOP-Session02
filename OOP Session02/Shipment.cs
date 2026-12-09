using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace C__OOP1
{
    public class Shipment
    {
        
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;
        private string _centerName;
        private Shipment[] _shipments;
        public DeliveryAddress Destination { get; set; }


        public Shipment(string trackingCode)
        {
            _trackingCode = "TRK-DEFAULT";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = new DeliveryAddress();

            TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _trackingCode = "TRK-DEFAULT";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = destination;
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }
        public string CenterName
        {
            get { return _centerName; }
            set 
            { 
                if (value.Length<20&&!(string.IsNullOrWhiteSpace(value)))
                    _centerName = value;
            }
        }

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public virtual decimal EstimatedCost => _deliveryFee + ((decimal)_weight * 5m);

     
        public void UpdateDeliveryFee(decimal delivery)
        {
            DeliveryFee = delivery;
        }
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return default;

                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _shipments.Length)
                    return;

                _shipments[index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null &&
                        string.Equals(_shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                    {
                        return _shipments[i];
                    }
                }

                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
        public void PrintShipment()
        {
            Console.WriteLine("----- Shipment Details -----");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight}");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee}");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine("----------------------------");
        }
    }
}