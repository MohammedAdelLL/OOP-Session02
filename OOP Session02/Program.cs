using C__OOP1;

namespace OOP_Session02
{
    internal class Program
    {
        public static void ProcessPayment(PaymentMethod method, decimal amount)
        {
            if (method == null)
            {
                Console.WriteLine("Invalid payment method.");
                return;
            }

            bool success = method.Charge(amount);
            Console.WriteLine($"{method.GetType().Name} | Charge {amount}: {(success ? "Success" : "Failed")} | Remaining Balance: {method.Balance}");
        }
        static void Main(string[] args)
        {
            #region Q01

            /*
              a) class (Reference Type) :
                    1-The object instance lives on the Heap; the variable holds a reference (address) pointing to it
                    2-Copies the reference; both variables point to the same object, so mutating through one is visible through the other
                    3-Can be null by default (can hold no object reference)
                    4-Supports single class inheritance (: BaseClass) and multiple interfaces; can be abstract or sealed
                struct (Value Type) :
                    1-The data itself lives inline (wherever the variable is declared: on the stack as a local, or embedded inside an object/array on the heap)
                    2-Copies the entire value (all fields); modifying a copy does not affect the original
                    3-Cannot be null directly (default value has all fields set to their defaults); use Nullable<T> / T? for nullability
                    4-Cannot inherit from another struct or class (inherits implicitly from System.ValueType), but can implement interfaces; implicitly sealed
              b) Shared state & identity,Polymorphism & extensibility,Cheaper passing for rich models,Safer evolution & fewer subtle bugs
                
             
             */

            #endregion

            #region Q02

            /*
             
             a) Shipment
             b) ExpressShipment
             c) TrackingCode
             d) Easier maintenance (Single Source of Truth): Update shared logic or properties in one place instead of editing every class and missing one
             */

            #endregion

            #region Q03

            // 1 & 2. Read the center name from the user and create a DeliveryCenter
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\n--- Enter Standard Shipment Data ---");
            Shipment standardShipment = ReadShipmentFromUser("Standard");

            Console.WriteLine("\n--- Enter Express Shipment Data ---");
            Shipment expressShipment = ReadShipmentFromUser("Express");

            Console.WriteLine("\n--- Enter International Shipment Data ---");
            Shipment internationalShipment = ReadShipmentFromUser("International");

            // 7. Add the shipments to the delivery center
            Console.WriteLine("\nAdding shipments to delivery center...");
            Console.WriteLine($"Standard added: {center.AddShipment(standardShipment)}");
            Console.WriteLine($"Express added: {center.AddShipment(expressShipment)}");
            Console.WriteLine($"International added: {center.AddShipment(internationalShipment)}");

            // 8. Print all shipments
            Console.WriteLine("\n--- All Shipments ---");
            center.PrintAllShipments();

            // 9. Search for a shipment using the existing tracking code indexer
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine();
            Shipment found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine("Shipment found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // 10. Remove one shipment using its tracking code
            Console.Write("\nEnter a tracking code to remove: ");
            string removeCode = Console.ReadLine();
            bool removed = center.RemoveShipment(removeCode);
            Console.WriteLine(removed ? "Shipment removed successfully." : "Shipment not found to remove.");

            // 11. Print the remaining shipments
            Console.WriteLine("\n--- Remaining Shipments ---");
            center.PrintAllShipments();
        }

        private static Shipment ReadShipmentFromUser(string shipmentType)
        {
            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            double.TryParse(Console.ReadLine(), out double weight);

            Console.Write("Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal deliveryFee);

            Console.Write("Destination City: ");
            string city = Console.ReadLine();

            Console.Write("Destination Street: ");
            string street = Console.ReadLine();

            Console.Write("Destination Building Number: ");
            int.TryParse(Console.ReadLine(), out int buildingNumber);

            DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);

            switch (shipmentType)
            {
                case "Standard":
                    return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);

                case "Express":
                    Console.Write("Extra Fee: ");
                    decimal.TryParse(Console.ReadLine(), out decimal extraFee);
                    return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);

                case "International":
                    Console.Write("Destination Country: ");
                    string country = Console.ReadLine();

                    Console.Write("Customs Fee: ");
                    decimal.TryParse(Console.ReadLine(), out decimal customsFee);

                    return new InternationalShipment(trackingCode, description, weight, deliveryFee, destination, country, customsFee);

                default:
                    return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);

                    #endregion
                    #region Session Task
                    PaymentMethod creditCard = new CreditCard(initialBalance: 500m, creditLimit: 300m);
                    PaymentMethod debitCard = new DebitCard(initialBalance: 500m);

                    ProcessPayment(creditCard, 700m); 
                    ProcessPayment(debitCard, 700m);
                    #endregion
            }

        }
    }
}
