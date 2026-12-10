using Session02.Practical;

namespace Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1) + 2) Create a DeliveryCenter with a name read from the user
            Console.WriteLine("Enter Delivery Center Name:");
            DeliveryCenter center = new DeliveryCenter(ReadString(""));

            // 3) + 6) Create a StandardShipment from user data
            Console.WriteLine("\n--- Standard Shipment Data ---");
            StandardShipment standard = new StandardShipment(
                ReadString("Tracking Code: "),
                ReadString("Description: "),
                ReadDecimal("Weight: "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress());

            // 4) + 6) Create an ExpressShipment from user data
            Console.WriteLine("\n--- Express Shipment Data ---");
            ExpressShipment express = new ExpressShipment(
                ReadString("Tracking Code: "),
                ReadString("Description: "),
                ReadDecimal("Weight: "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress(),
                ReadDecimal("Extra Fee: ", allowZero: true));

            // 5) + 6) Create an InternationalShipment from user data
            Console.WriteLine("\n--- International Shipment Data ---");
            InternationalShipment international = new InternationalShipment(
                ReadString("Tracking Code: "),
                ReadString("Description: "),
                ReadDecimal("Weight: "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress(),
                ReadString("Destination Country: "),
                ReadDecimal("Customs Fee: ", allowZero: true));

            // 7) Add the shipments to the center
            // (each child object is stored as a Shipment in the center's array)
            Console.WriteLine();
            AddToCenter(center, standard);
            AddToCenter(center, express);
            AddToCenter(center, international);

            // 8) Print all shipments
            PrintHeader($"Delivery Center : {center.CenterName}");
            center.PrintAllShipments();

            // 9) Search using the existing tracking code indexer
            Console.WriteLine("\nEnter Tracking Code to Search:");
            Shipment? found = center[ReadString("")];
            Console.WriteLine();
            if (found != null)
            {
                Console.WriteLine("Shipment Found:\n");
                found.PrintShipment();
            }
            else
                Console.WriteLine("Shipment Not Found.");

            // 10) Remove one shipment using its tracking code
            Console.WriteLine("\nEnter Tracking Code to Remove:");
            string codeToRemove = ReadString("");
            Console.WriteLine();
            if (center.RemoveShipment(codeToRemove))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");

            // 11) Print the remaining shipments
            PrintHeader("Remaining Shipments");
            center.PrintAllShipments();
        }

        #region Helpers

        static void AddToCenter(DeliveryCenter center, Shipment shipment)
        {
            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery center is full. Shipment not added.");
        }

        static void PrintHeader(string title)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine(title);
            Console.WriteLine("========================================");
        }

        static DeliveryAddress ReadAddress()
        {
            string city = ReadString("City: ");
            string street = ReadString("Street: ");
            int buildingNumber = ReadInt("Building Number: ");
            return new DeliveryAddress(city, street, buildingNumber);
        }

        #endregion

        #region Input Helpers

        // Keeps asking until the user enters a non-empty value
        static string ReadString(string prompt)
        {
            string? input;
            do
            {
                Console.Write(prompt);
                input = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(input));
            return input.Trim();
        }

        // Keeps asking until the user enters a valid number
        // (> 0 by default, >= 0 when allowZero is true)
        static decimal ReadDecimal(string prompt, bool allowZero = false)
        {
            decimal value;
            string rule = allowZero ? ">= 0" : "> 0";
            Console.Write(prompt);
            while (!decimal.TryParse(Console.ReadLine(), out value) || value < 0 || (!allowZero && value == 0))
                Console.Write($"Invalid value, must be a number {rule}. {prompt}");
            return value;
        }

        static int ReadInt(string prompt)
        {
            int value;
            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out value) || value <= 0)
                Console.Write($"Invalid value, must be a whole number > 0. {prompt}");
            return value;
        }

        #endregion
    }
}
