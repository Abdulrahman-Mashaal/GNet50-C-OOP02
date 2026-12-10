namespace Session02.Practical
{
    // Standard shipment: no additional properties, uses the base cost formula
    public class StandardShipment : Shipment
    {
        #region Constructors

        // Constructor chaining: passes all inherited members to the Shipment constructor
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        #endregion

        #region Properties

        protected override string ShipmentType
        {
            get { return "Standard Shipment"; }
        }

        #endregion
    }
}
