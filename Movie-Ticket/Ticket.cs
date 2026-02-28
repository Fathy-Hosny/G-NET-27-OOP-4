using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment04.Movie_Ticket
{
    public class Ticket
    {
        private int _ticketId;
        private string _movieName;
        private decimal _price;
        private decimal _taxRate; 
        public Ticket(int ticketId, string movieName, decimal taxRate)
        {
            _ticketId = ticketId;
            _movieName = movieName;
            _taxRate = taxRate;
        }

        public decimal PriceAfterTax 
            => _price * (1 + _taxRate);

        public void SetPrice(decimal price)
            => _price = price;
        public void SetPrice(decimal basePrice, decimal multiplier)
            => _price = basePrice * multiplier;

        public virtual void PrintTicket()
        {
            
            Console.Write($"Ticket #{_ticketId} | {_movieName} | Tax: {_taxRate * 100}% | Price: {_price} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }
    }
}
