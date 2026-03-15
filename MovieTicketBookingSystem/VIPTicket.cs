

namespace MovieTicketBookingSystem
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; } = 50;
        public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price + 50m)
        {
            LoungeAccess = loungeAccess;
        }
        public override void Print()
        {
            Console.WriteLine(base.ToString() +$" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: 50 EGP");
        }
        public override decimal FinalPrice()
        {
            return (Price + ServiceFee) * 1.14m;
        }

        public override string Category() => "VIP";
    }
}
