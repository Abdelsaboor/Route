namespace OOPsession_3
{
    public class DeliveryCenter
    {
        private Shipment?[] _shipments;

        public string CenterName { get; set; }
        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment?[20];
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    return _shipments[index];
                }

                return null;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    return null;
                }

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                    {
                        return _shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || string.IsNullOrWhiteSpace(shipment.TrackingCode))
            {
                return false;
            }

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

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                {
                    for (int j = i; j < _shipments.Length - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }

                    _shipments[_shipments.Length - 1] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(CenterName);
            Console.WriteLine("==========================================\n");

            if (Driver != null)
            {
                Console.WriteLine($"Driver : {Driver.FullName}\n");
            }

            Console.WriteLine("------------------------------------------");

            foreach (Shipment? shipment in _shipments)
            {
                if (shipment != null)
                {
                    Console.WriteLine();
                    shipment.PrintShipment();
                    Console.WriteLine("\n------------------------------------------");
                }
            }
        }
    }
}
