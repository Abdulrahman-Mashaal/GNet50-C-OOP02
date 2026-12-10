namespace Session02.Practical
{
    public class Shipment
    {
        #region Private Fields
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;
        #endregion

        #region Constructors

        // Constructor 1: tracking code only, everything else gets default values
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // Constructor 2: all data
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            // Start from valid defaults, so if an argument is invalid
            // the setter keeps this default and the object stays valid
            _trackingCode = "N/A";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;

            // Assign through the properties so the validation rules apply
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        #endregion

        #region Properties

        // Read-only from outside: public getter, private setter with validation
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
                // invalid -> keep previous valid value
            }
        }

        // Read/write with validation
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        // Read/write with validation
        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        // Public getter, private setter
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // Public read/write
        public DeliveryAddress Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        // Calculated on request, not stored in a field.
        // virtual -> child classes can override it to add their own fees
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // Title printed above the shipment details; each child class overrides it
        protected virtual string ShipmentType
        {
            get { return "Shipment"; }
        }

        #endregion

        #region Methods

        // Updates the fee only when newFee > 0
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Prints all shipment information including the estimated cost
        public void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} KG");
            Console.WriteLine($"Delivery Fee       : {DeliveryFee} EGP");
            Console.WriteLine($"Destination        : {Destination.GetFullAddress()}");
            PrintAdditionalDetails();   // extra lines of the child class (if any)
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }

        // Child classes override this to print their own extra properties
        protected virtual void PrintAdditionalDetails()
        {
        }

        #endregion
    }
}
