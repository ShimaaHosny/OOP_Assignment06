using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBookingSystem
{
    public partial class Cinema
    {
        public void PrintAllTickets()
        {
            foreach (var ticket in _tickets)
            {
                ticket?.Print();
            }
        }

        public void ShowStatistics()
        {
            int count = 0;

            foreach (var ticket in _tickets)
            {
                if (ticket != null)
                    count++;
            }

            Console.WriteLine($"Total tickets: {count}");
        }
    }
}
