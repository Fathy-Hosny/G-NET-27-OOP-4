using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment04.Movie_Ticket
{
    public class StandardTicket : Ticket
    {
        private string _seatNumber;

     
        public StandardTicket(int id, string name, decimal tax, string seat) : base(id, name, tax)
        {
            _seatNumber = seat;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"\n  Seat: {_seatNumber}");
        }
    }

    
}
