using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBookingSystem
{
    public static class TicketExtensions
    {
        public static string GenerateReceipt(this Ticket t)
        {
            return $"""
              ========== RECEIPT ==========
                Movie    : {t.MovieName}
                Type     : {t.Category()}
                Final    : {t.FinalPrice():F2}
                Status   : {(t.IsBooked ? "Booked" : "Not Booked")}
              =============================
              """;
        }

        public static decimal TotalRevenue(this Ticket[] tickets)
        {
            decimal total = 0;

            foreach (var t in tickets)
            {
                if (t != null && t.IsBooked)
                    total += t.FinalPrice();
            }
            return total;
        }
    }
}
