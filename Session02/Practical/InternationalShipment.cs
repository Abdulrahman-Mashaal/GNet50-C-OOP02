namespace Session02.Practical
{
    // International shipment: adds a destination country and a customs fee
    public class InternationalShipment : Shipment
    {
        #region Private Fields
        private string _destinationCountry;
        private decimal _customsFee;
        #endregion

        #region Constructors

        // Constructor chaining: inherited members go to the Shipment constructor,
        // then the new properties are set here
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = "Unknown";   // valid default
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        #endregion

        #region Properties

        // Cannot be null, empty or whitespace -> keep previous valid value
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        // Must be >= 0, invalid value -> keep previous valid value (default 0)
        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        // DeliveryFee + (Weight × 5) + CustomsFee
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }

        protected override string ShipmentType
        {
            get { return "International Shipment"; }
        }

        #endregion

        #region Methods

        protected override void PrintAdditionalDetails()
        {
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee} EGP");
        }

        #endregion
    }
}
