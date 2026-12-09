using System;
using C__OOP1;

namespace OOP_Session02
{
    public class DeliveryCenter
    {
        private readonly Shipment[] _shipments;
        private int _count;

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName = "Main Delivery Center")
        {
            CenterName = string.IsNullOrWhiteSpace(centerName) ? "Main Delivery Center" : centerName.Trim();
            _shipments = new Shipment[20];
            _count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    return default;

                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _count || value == null)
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

                for (int i = 0; i < _count; i++)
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
            if (shipment == null || _count >= _shipments.Length)
                return false;

            _shipments[_count] = shipment;
            _count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i] != null &&
                    string.Equals(_shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }

                    _shipments[_count - 1] = null;
                    _count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"=== Delivery Center: {CenterName} (Shipments: {_count}/{_shipments.Length}) ===");

            if (_count == 0)
            {
                Console.WriteLine("No shipments stored.");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i] != null)
                {
                    _shipments[i].PrintShipment();
                }
            }
        }
    }
}