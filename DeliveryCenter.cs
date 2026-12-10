using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal class DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;

        public string CenterName { get; set; }

        public DeliveryCenter()
        {
            _shipments = new Shipment[20];
            _count = 0;
        }

        public Shipment this[int i]
        {
            get
            {
                if (_shipments != null && i >= 0 && i < _count)
                {
                    return _shipments[i];
                }
                return default;
            }
            set
            {
                if (_shipments != null && i >= 0 && i < _count)
                {
                    _shipments[i] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (_shipments == null || string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                    {
                        return _shipments[i];
                    }
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (_shipments == null)
                _shipments = new Shipment[20];

            if (_count < _shipments.Length)
            {
                _shipments[_count] = shipment;
                _count++;
                return true;
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (_shipments == null || string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode == trackingCode)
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
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine("==========================================");

            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine("------------------------------------------");
            }
        }
    }
}
