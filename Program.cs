using G_NET_7_CsharpOOP1;
using NET_7_OOP_5.Classes.Tickets;
using NET_7_OOP_6.Classes.Cinema;

namespace NET_7_OOP_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            #region Question 1
            /*
             * Q1 : What is abstraction in OOP? How is it different from
             * encapsulation? Give a real-world example (not from the session)
             * that shows the difference between the two.
             */
            // Abstraction is the process of exposing only what the user needs and hiding how it is implemented.
            // Abstraction -> What to show
            // Encapsulation -> How to protect
            // Example: (Coffee Machine)
            // Abstraction => You press "Esspresso" or "Latte", and the machine prepares the drink for you.
            //             => you don't know how it is created, you don't know the operations inside the machine.
            //             => you don't see the coffee grinded, Heating the water, ...
            // Encapsulation => the machine has Heating System, grinder, temprature sensor...
            //               => These parts are inside the machine and you cannot directly touch or control them.
            //               => you cannot open the heating system and change the temprature for example.
            #endregion

            #region Question 2
            /*
             * Q2 : What is the difference between an abstract class and an interface?
             * Give at least four differences. When would you choose one over the other?
             */
            // Abstract class => "What you are"
            //                => defines an identity & shared behavior
            //                => Don't allow multiple inheritance
            //                => represents partial abstraction of something.
            //                => Has Constructors or fields.

            // Use Abstract class when you want to define an "is-a" hieratchy.
            // also Use Abstract class when you have common implementations
            // also use Abstract class when you want to define an identity

            // Interface => "What you can do"
            //           => Defines roles and behavior
            //           => Allow Multiple inheritance/implementation
            //           => represents full abstraction of something
            //           => Has No constructors or fields, ONLY methods are allowed

            // Use Interface when you anly want to define behavior
            // Also use Interface when you have different implementations for the same method
            // use Interface when you want to apply loosly coupling
            #endregion

            #region Question 3
            /*a) Can you write: Appliance a = new Appliance("LG"); ? Why or why not?*/
            // No, this is invalid
            // Appliance is an Abstract class so we cannot create objects from it.
            //=================================================================================
            /*
             * b) What is the difference between the three methods: PowerConsumption(), Status(),
             * and Label()? Why did the designer make each one abstract, virtual, or concrete?
             */
            // PowerConsumption() => this ia an abstract method
            //                    => the designer make it abstract because each sub-class/appliance has a different power consumption.
            //                    => This method must be implemented by the sub-classes.
            // Status() => this a virtual method where it has a default implementation but the subclasses are allowed to override it.
            //          => it can be overridden
            //          => the designer make it virtual because some appliances may have different status
            // Label() => this is a concrete method
            //         => it cannot be overriden
            //         => the designer make it concrete because its implementation is common between all appliances.
            //=================================================================================
            /*
             * c) If you call Status() on a Toaster object, what will it return? Why?
             */
            // it will return Standby
            // because Toaster does NOT ovveride Status() so the default implementation on the base class will be executed.
            #endregion

            #region Question 4
            /*
             * a) What is a partial class? Why would a developer split Calculator into two files?
             */
            // Partial class is compile-time feature that allows you to split a class among multiple files
            // To organize the code, improve readibility by spliting the large class into two files, and to improve team collaboration.
            //=================================================================================
            /*
             *b) What is a partial method? What happens if the OnCalculated()
             *   implementation in Calculator.Logging.cs is deleted — will the
             *   code still compile? Why?
             */
            // A partial method is declared in one part of a partial class and optionally implemented in another part.
            // Yes The code will still compile.
            // Because the compiler removes the method call completely so it acts like it does NOT exist.
            //=================================================================================
            /*
             * c) What is an extension method? What are the three rules for writing one?
             */
            // An extension method lets you add new methods to an existing type without modifying
            // its source code, without inheritance, and without recompiling.
            // Rules:
            // 1- It must be inside a static class.
            // 2- The method itself must be static.
            // 3- The first parameter must use the this keyword.
            //=================================================================================
            /*
             * d) What will the following code print?
                  Calculator calc = new Calculator();
                  double result = calc.Add(19.5, 0.5);
                  Console.WriteLine(result.ToCurrency());
             */
            // Log: result = 20
            // $20.00
            #endregion
            #endregion

            #region Part 02 : Practical (Extending the Movie Ticket Booking System)
            Cinema cinema = new Cinema("VOX Cinema");
            cinema.OpenCinema();

            // --- a) Try to create a plain Ticket object
            // Ticket t = new Ticket("Test", 100); // ERROR: Cannot create instance of abstract type 'Ticket'

            StandardTicket standard = new StandardTicket("Inception", 80m, new Seat('A', 5));
            VIPTicket vip = new VIPTicket("Avengers", 200m, loungeAccess: true);
            IMAXTicket imax = new IMAXTicket("Dune", 130m, is3D: true);

            standard.BookTicket();
            vip.BookTicket();
            imax.BookTicket();

            cinema.AddTicket(standard);
            cinema.AddTicket(vip);
            cinema.AddTicket(imax);

            cinema.Print();

            Ticket[] tickets = { standard, vip, imax };
            Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");
            foreach (Ticket t in tickets)
            {
                Console.WriteLine($"{t.GetType().Name} => Final Price: {t.CalculateTotalPrice():0.00}");
            }

            Console.WriteLine("\n--- Extension Method: Receipt ---");
            Console.WriteLine(vip.GenerateReceipt());

            Console.WriteLine("\n--- Extension Method: Total Revenue ---");
            Console.WriteLine($"Total Revenue: {tickets.TotalRevenue():0.00}");

            cinema.CloseCinema();
            #endregion
        }
    }
}
