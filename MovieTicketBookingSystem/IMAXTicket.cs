using System;
using System.Collections.Generic;
using System.Text;

namespace MovieTicketBookingSystem
{
    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }
        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, is3D == true ? price + 30m : price)
        {
            Is3D = is3D;
        }
        public override void Print()
        {
            Console.WriteLine(base.ToString() + $" | IMAX 3D: {(Is3D ? "Yes" : "No")}");
        }
        public override decimal FinalPrice()
        {
            return (Is3D ? Price + 30 : Price) * 1.14m;
        }

        public override string Category() => "IMAX";
    }
}
