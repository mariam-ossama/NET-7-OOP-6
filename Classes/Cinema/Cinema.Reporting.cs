using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NET_7_OOP_5.Interfaces;
using NET_7_OOP_5.Classes.Tickets;

namespace NET_7_OOP_6.Classes.Cinema
{
    internal partial class Cinema: IPrintable
    {
        public static void ProcessTicket(Ticket t)
        {
            t.Print();
        }
        public void Print()
        {
            Console.WriteLine("\n========== All Tickets ==========");

            foreach (var ticket in _tickets)
            {
                if (ticket != null)
                {
                    ticket.Print();
                }
            }
        }
    }
}
