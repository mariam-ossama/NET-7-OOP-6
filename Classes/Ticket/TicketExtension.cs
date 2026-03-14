using System;
using System.Collections.Generic;
using System.Text;
namespace NET_7_OOP_5.Classes.Tickets
{
    internal static class TicketExtension
    {
        public static string GenerateReceipt(this Ticket ticket)
        {
            return $"Receipt\n" +
                   $"Ticket #{ticket.TicketId}\n" +
                   $"Movie: {ticket.MovieName}\n" +
                   $"Price After Tax: {ticket.CalculateTotalPrice()} EGP\n" +
                   $"Booking Ref: {ticket.BookingReference}\n";
        }
        public static decimal TotalRevenue(this Ticket[] tickets)
        {
            decimal total = 0;

            foreach (var t in tickets)
            {
                if (t != null && t.BookingStatus)
                    total += t.CalculateTotalPrice();
            }

            return total;
        }
    }

}
