using MovieTicketBookingSystem.Interfaces;
using System.Buffers;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace MovieTicketBookingSystem
{
    public partial class Cinema
    {
        public string CinemaName { get; set; } = string.Empty;

        private Projector _projector = new();
        //public Cinema(string cinemaName)
        //{
        //    CinemaName= cinemaName;
        //}

        public void OpenCinema()
        {
            _projector.Start();
        }
        public void CloseCinema()
        {
            _projector.Stop();
        }
    }
}
