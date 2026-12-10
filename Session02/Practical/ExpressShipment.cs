namespace Session02.Practical
{
    // Express shipment: adds an extra fee to the estimated cost
    public class ExpressShipment : Shipment
    {
        #region Private Fields
        private decimal _extraFee;
        #endregion

        #region Constructors

        // Constructor chaining: inherited members go to the Shipment constructor,
        // then ExtraFee is set here
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        #endregion

        #region Properties

        // Must be >= 0, invalid value -> keep previous valid value (default 0)
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        // DeliveryFee + (Weight × 5) + ExtraFee
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        protected override string ShipmentType
        {
            get { return "Express Shipment"; }
        }

        #endregion

        #region Methods

        protected override void PrintAdditionalDetails()
        {
            Console.WriteLine($"Extra Fee          : {ExtraFee} EGP");
        }

        #endregion
    }
}
