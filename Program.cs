namespace G_NET_42_OOP_6
{
    internal class Program
    {
        #region Part01
            #region Q1: Abstraction vs Encapsulation

            // Abstraction:
            // Hides implementation details and shows only essential behavior.
            // Focuses on "what the object does".

            // Encapsulation:
            // Wraps data and methods together and restricts access using access modifiers.
            // Focuses on protecting data.

            // Difference:
            // - Abstraction → hides complexity
            // - Encapsulation → hides data

            // Real-world example:
            // Car:
            // - Abstraction: Driving using steering wheel without knowing engine details.
            // - Encapsulation: Engine parts are hidden and protected inside the car.

            #endregion


            #region Q2: Abstract Class vs Interface

            // Differences:

            // 1. Abstract class can have fields, interface cannot.
            // 2. Abstract class can have implemented methods, interface mainly defines methods.
            // 3. Class can inherit ONE abstract class, but implement MULTIPLE interfaces.
            // 4. Abstract class can have constructors, interface cannot.
            // 5. Abstract class supports access modifiers, interface methods are public by default.

            // When to use:
            // - Abstract class → when sharing common code/state.
            // - Interface → when defining a contract for different classes.

            #endregion


            #region Q3: Appliance Code

            // a) Can we write:
            // Appliance a = new Appliance("LG");

            // Answer:
            // No → because Appliance is abstract and cannot be instantiated.


            // b) Method differences:

            // PowerConsumption():
            // - Abstract → must be implemented by derived classes.

            // Status():
            // - Virtual → has default implementation, can be overridden.

            // Label():
            // - Concrete → fully implemented and shared.


            // c) Calling Status() on Toaster:

            // Output: "Standby"
            // Reason: Toaster does not override Status(), so it uses base implementation.

            #endregion


            #region Q4: Partial Classes & Extension Methods

            // a) Partial class:

            // Allows splitting a class into multiple files.
            // Improves organization and teamwork.


            // b) Partial method:

            // Declared in one file, optionally implemented in another.

            // If implementation is removed:
            // - Code still compiles
            // - Method call is removed by compiler


            // c) Extension method:

            // Adds new methods to existing classes without modifying them.

            // Rules:
            // 1. Must be in a static class
            // 2. Must be static method
            // 3. First parameter uses "this"


            // d) Output:

            // calc.Add(19.5, 0.5) = 20.0
            // Console prints:
            // Log: result = 20
            // $20.00

        #endregion
        #endregion
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();
            cinema.Open();

            // ❌ Cannot create abstract class
            // Ticket t = new Ticket("Test", 100);

            // Create tickets
            Ticket t1 = new StandardTicket("Inception", 80, "A5");
            Ticket t2 = new VIPTicket("Avengers", 200, true, 50);
            Ticket t3 = new IMAXTicket("Dune", 130, true);

            // Book all
            t1.Book();
            t2.Book();
            t3.Book();

            // Add to cinema
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            // Print all
            cinema.PrintAllTickets();

            // Polymorphism
            Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");
            Ticket[] arr = { t1, t2, t3 };

            foreach (var t in arr)
            {
                Console.WriteLine($"{t.GetType().Name} => Final Price: {t.CalculateFinalPrice():F2}");
            }

            // Extension method: receipt
            Console.WriteLine("\n--- Extension Method: Receipt ---");
            Console.WriteLine(t2.GetReceipt());

            // Extension method: total revenue
            Console.WriteLine("\n--- Extension Method: Total Revenue ---");
            Console.WriteLine($"Total Revenue: {arr.TotalRevenue():F2}");

            cinema.Close();
        }
    }
}
