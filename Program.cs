/*
Part 01: Theoretical Questions

Q1 a) Method overloading: same method name in the same class but with
   different parameters. Method overriding: a child class gives a new body to
   a virtual method of its parent, with the same name and parameters.

Q1 b) Static (early) binding: the compiler decides which method to call at
   compile time (like overloading). Dynamic (late) binding: the program
   decides at run time, based on the real type of the object (like virtual
   and override).

Q2 a) sealed on a class means nobody can inherit from this class.

Q2 b) A sealed class stops inheritance of the whole class. A sealed method
   (sealed override) only stops other classes from overriding that one method,
   and the class itself can still be inherited.

Q2 c) No. A sealed method cannot be overridden again, because sealed means the
   chain stops here, and the compiler gives an error if a child tries.
*/

Console.WriteLine("Enter Driver Data");
int driverId;
Console.Write("Driver Id: ");
while (!int.TryParse(Console.ReadLine(), out driverId))
{
    Console.Write("Invalid number, try again: ");
}
Console.Write("Full Name: ");
string driverName = Console.ReadLine();
Console.Write("Phone Number: ");
string driverPhone = Console.ReadLine();
Driver driver = new Driver(driverId, driverName, driverPhone);

Console.Write("Enter Delivery Center Name: ");
string centerName = Console.ReadLine();
DeliveryCenter center = new DeliveryCenter(centerName);
center.Driver = driver;

Console.WriteLine("\nEnter Standard Shipment Data");
Console.Write("Tracking Code: ");
string code1 = Console.ReadLine();
Console.Write("Description: ");
string desc1 = Console.ReadLine();
decimal weight1;
Console.Write("Weight: ");
while (!decimal.TryParse(Console.ReadLine(), out weight1))
{
    Console.Write("Invalid number, try again: ");
}
decimal fee1;
Console.Write("Delivery Fee: ");
while (!decimal.TryParse(Console.ReadLine(), out fee1))
{
    Console.Write("Invalid number, try again: ");
}
Console.Write("City: ");
string city1 = Console.ReadLine();
Console.Write("Street: ");
string street1 = Console.ReadLine();
int building1;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building1))
{
    Console.Write("Invalid number, try again: ");
}
DeliveryAddress address1 = new DeliveryAddress(city1, street1, building1);
StandardShipment standard = new StandardShipment(code1, desc1, weight1, fee1, address1);

Console.WriteLine("\nEnter Express Shipment Data");
Console.Write("Tracking Code: ");
string code2 = Console.ReadLine();
Console.Write("Description: ");
string desc2 = Console.ReadLine();
decimal weight2;
Console.Write("Weight: ");
while (!decimal.TryParse(Console.ReadLine(), out weight2))
{
    Console.Write("Invalid number, try again: ");
}
decimal fee2;
Console.Write("Delivery Fee: ");
while (!decimal.TryParse(Console.ReadLine(), out fee2))
{
    Console.Write("Invalid number, try again: ");
}
Console.Write("City: ");
string city2 = Console.ReadLine();
Console.Write("Street: ");
string street2 = Console.ReadLine();
int building2;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building2))
{
    Console.Write("Invalid number, try again: ");
}
DeliveryAddress address2 = new DeliveryAddress(city2, street2, building2);
decimal extraFee;
Console.Write("Extra Fee: ");
while (!decimal.TryParse(Console.ReadLine(), out extraFee))
{
    Console.Write("Invalid number, try again: ");
}
ExpressShipment express = new ExpressShipment(code2, desc2, weight2, fee2, address2, extraFee);

Console.WriteLine("\nEnter International Shipment Data");
Console.Write("Tracking Code: ");
string code3 = Console.ReadLine();
Console.Write("Description: ");
string desc3 = Console.ReadLine();
decimal weight3;
Console.Write("Weight: ");
while (!decimal.TryParse(Console.ReadLine(), out weight3))
{
    Console.Write("Invalid number, try again: ");
}
decimal fee3;
Console.Write("Delivery Fee: ");
while (!decimal.TryParse(Console.ReadLine(), out fee3))
{
    Console.Write("Invalid number, try again: ");
}
Console.Write("City: ");
string city3 = Console.ReadLine();
Console.Write("Street: ");
string street3 = Console.ReadLine();
int building3;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building3))
{
    Console.Write("Invalid number, try again: ");
}
DeliveryAddress address3 = new DeliveryAddress(city3, street3, building3);
Console.Write("Destination Country: ");
string country = Console.ReadLine();
decimal customsFee;
Console.Write("Customs Fee: ");
while (!decimal.TryParse(Console.ReadLine(), out customsFee))
{
    Console.Write("Invalid number, try again: ");
}
InternationalShipment international = new InternationalShipment(code3, desc3, weight3, fee3, address3, country, customsFee);

center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

Console.WriteLine();
Console.WriteLine("========================================");
Console.WriteLine("Delivery Center");
Console.WriteLine("========================================");
Console.WriteLine();
center.PrintAllShipments();

Console.WriteLine("========================================");
Console.WriteLine();
Console.WriteLine("Printing Using DeliveryHelper...");
Console.WriteLine();
DeliveryHelper.PrintShipmentDetails(standard);
Console.WriteLine();
Console.WriteLine("Standard Shipment Printed Successfully.");
Console.WriteLine();
DeliveryHelper.PrintShipmentDetails(express);
Console.WriteLine();
Console.WriteLine("Express Shipment Printed Successfully.");
Console.WriteLine();
DeliveryHelper.PrintShipmentDetails(international);
Console.WriteLine();
Console.WriteLine("International Shipment Printed Successfully.");
Console.WriteLine();

Console.WriteLine("========================================");
Console.WriteLine();
Console.WriteLine("Updating Weight...");
Console.WriteLine();
Console.WriteLine($"Original Weight : {standard.Weight} KG");
Console.WriteLine();
standard.UpdateWeight(5);
Console.WriteLine($"Updated Weight : {standard.Weight} KG");
Console.WriteLine();
standard.UpdateWeight(5, 0.5m);
Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
Console.WriteLine();

Console.WriteLine("========================================");
Console.WriteLine();
Console.WriteLine("Printing Using Shipment[]...");
Console.WriteLine();
Shipment[] shipments = { standard, express, international };
foreach (Shipment s in shipments)
{
    s.PrintShipment();
    Console.WriteLine();
}
Console.WriteLine("========================================");

// Sealed class: CompletedShipment is sealed, so "class X : CompletedShipment"
// gives a compile error because a sealed class cannot be inherited.
//
// Sealed method: PriorityInternationalShipment overrides GenerateCustomsReport
// with "sealed override", so a class that inherits from
// PriorityInternationalShipment cannot override GenerateCustomsReport again.
