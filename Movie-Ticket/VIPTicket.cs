using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment04.Movie_Ticket
{
    public class VIPTicket : Ticket
    {
        private decimal _serviceFee;
        private bool _loungeAccess;

        public VIPTicket(int id, string name, decimal tax, bool lounge, decimal fee) : base(id, name, tax)
        {
            _loungeAccess = lounge;
            _serviceFee = fee;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Lounge: {(_loungeAccess ? "Yes" : "No")} | Service Fee: {_serviceFee} EGP");
        }
    }
}
