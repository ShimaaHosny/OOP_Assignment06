using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBookingSystem
{
    public partial class Cinema
    {
        private Ticket[] _tickets = new Ticket[20];

        public void AddTicket(Ticket ticket)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = ticket;
                    break;
                }
            }
        }

        public Ticket[] GetTickets()
        {
            return _tickets;
        }
    }
}
