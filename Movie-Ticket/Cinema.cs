using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment04.Movie_Ticket
{
    using System;
    using System.Collections.Generic;

    public class Cinema
    {

        private List<Ticket> _tickets = new List<Ticket>();

  
        public void Open()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            Console.WriteLine("Projector started.\n");
        }

       
        public void AddTicket(Ticket t)
        {
            _tickets.Add(t);
        }

     
        public void PrintAllTickets()
        {
            Console.WriteLine("========== All Tickets ==========");
            foreach (var ticket in _tickets)
            {
                ticket.PrintTicket();
            }
        }

        
        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine("\n========== Process Single Ticket ==========");
            t.PrintTicket();
        }

        public void Close()
        {
            Console.WriteLine("\n========== Cinema Closed ==========");
            Console.WriteLine("Projector stopped.");
        }
    }
}
