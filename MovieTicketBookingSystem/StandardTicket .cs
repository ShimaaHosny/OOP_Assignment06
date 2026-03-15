using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBookingSystem
{
    public class StandardTicket : Ticket
    {
        public string SeatNumber { get; }

        public StandardTicket(string movieName, decimal price, string seatNumber): base(movieName, price)
        {
            if (string.IsNullOrWhiteSpace(seatNumber))
                throw new ArgumentException("Seat number cannot be empty.");

            SeatNumber = seatNumber;
        }

        public override void Print()
        {
            Console.WriteLine(base.ToString() + $" | Seat: {SeatNumber}");
        }

        public override decimal FinalPrice()
        {
            return Price * 1.14m;
        }

        public override string Category() => "Standard";
    }
}
