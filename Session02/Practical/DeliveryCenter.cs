namespace Session02.Practical
{
    public class DeliveryCenter
    {
        #region Private Fields
        private Shipment?[] _shipments = new Shipment?[10];
        #endregion

        #region Indexers

        // Integer indexer: get/set a shipment by position
        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;            // invalid index -> null
                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _shipments.Length)
                    return;                 // invalid index -> do nothing
                _shipments[index] = value;
            }
        }

        // String indexer: first shipment with a matching tracking code, or null
        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                        return _shipments[i];
                }
                return null;
            }
        }

        #endregion

        #region Methods

        // Adds the shipment to the first empty position; false when the center is full
        public bool AddShipment(Shipment shipment)
        {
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

        #endregion
    }
}
