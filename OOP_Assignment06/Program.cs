using MovieTicketBookingSystem;

namespace OOP_Assignment06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 01
            #region Q.1
            /*
             Abstraction : Focus on what an object does, not how it does it.
             Encapsulation : Focuses on how the data is protected and controlled inside the object.

            Example (Coffee Machine):
            When someone uses a coffee machine, they only press a button like Espresso or Cappuccino.
            They don’t see the internal process of heating water, grinding beans, or controlling pressure.
            This is abstraction because the complex process is hidden behind a simple interface.

            Inside the coffee machine system, components like water temperature and pressure are controlled internally 
            and cannot be directly changed by the user. These values are managed through specific functions of the machine.
            This is encapsulation, because the internal data and operations are protected and controlled within the system.
             */

            #endregion
            #region Q.2
            /*
             Interface :Multiple inheritance needed ,doesn't require Shared implementation, doesn't have constructors / fields,
            Loose coupling / extensibility.
             */
            #endregion
            #region Q.3
            /*
             a) No, because Appliance is an abstract class, and abstract classes cannot be instantiated directly.
             b) PowerConsumption() --> abstract
                Status() --> virtual
                Label() --> concrete 
            The designer used:
            abstract: when every subclass must provide its own implementation,
            virtual: when a default behavior exists but subclasses may customize it,
            concrete: when the same behavior should be reused by all subclasses.
            c) it will return "Standby",because Toaster does not override the virtual Status().
             */
            #endregion
            #region Q.4
            /*
            a) A partial class allows you to split a single class definition across multiple files ,
             the compiler merges them into one class.
             Organize large classes,Team collaboration,Enable code generation,Protect manual code.
            b) A partial method is declared in one part of a partial class and optionally implemented in another part.
                Yes,Because partial methods are optional. 
                If the compiler does not find an implementation, it removes the method call and declaration during compilation.
            c) An extension method lets you add new methods to an existing type without modifying its source code, 
                without inheritance, and without recompiling.
                1️. static class , 2️. static method , 3️. this on 1st param.
            d) $20.00
             */
            #endregion
            #endregion
            #region part 02
            Console.WriteLine("=== Cinema Opened ===");

            // a) Compiler prevents creating plain Ticket
            // Ticket t = new Ticket("Test", 100);  
            // ERROR: Cannot create instance of abstract type 'Ticket'

            // b) Create tickets
            Ticket standardTicket = new StandardTicket("Inception", 80, "A5");
            Ticket vipTicket = new VIPTicket("Avengers", 200, true);
            Ticket imaxTicket = new IMAXTicket("Dune", 130, true);
            standardTicket.Book();
            vipTicket.Book();
            imaxTicket.Book();

            Cinema cinema = new Cinema();

            cinema.AddTicket(standardTicket);
            cinema.AddTicket(vipTicket);
            cinema.AddTicket(imaxTicket);

            Console.WriteLine("\n--- All Tickets (from Cinema.Reporting) ---");
            cinema.PrintAllTickets();

            // d) Polymorphism
            Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");

            Ticket[] tickets = { standardTicket, vipTicket, imaxTicket };

            foreach (var t in tickets)
            {
                Console.WriteLine($"{t.GetType().Name} => Final Price: {t.FinalPrice():F2}");
            }

            // e) Extension method: Receipt
            Console.WriteLine("\n--- Extension Method: Receipt ---");

            Console.WriteLine(vipTicket.GenerateReceipt());

            // f) Extension method: Total Revenue
            Console.WriteLine("\n--- Extension Method: Total Revenue ---");

            decimal revenue = tickets.TotalRevenue();
            Console.WriteLine($"Total Revenue: {revenue:F2}");

            Console.WriteLine("\n=== Cinema Closed ===");
            #endregion
        }
    }
}
