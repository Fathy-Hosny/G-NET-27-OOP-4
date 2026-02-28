using Assignment04.Movie_Ticket;

namespace Assignment04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01_Part01
            /*
             
              What is the difference between static binding and dynamic binding?
            When does each one happen?
             
             */

            // Static binding is Overloding-method hidden at compile time
            // dynamic binding is Overriding at runtime

            #endregion


            #region Question02_Part01

            /*
             
              What is the difference between method overloading
                and method overriding?
             
             */

            // Method overloading is when you have multiple methods with the same name but different parameters 
            // Method overriding is when you have a method in a child class that has the same name and parameters as a method in the parent class

            #endregion


            #region Question03_Part01

            /*
             
              What keywords are used for Method Overriding? 
            What does each one mean ?
             
             */

            // The keywords used for meyjod Overriding are virtaul , override and base
            // virtual is used in the parent class to indicate
            // and override is used in child class to indicate this method is overriding the parent method
            // base is used child class to call the parent method

            #endregion




            #region Part02

           
            

            Cinema myCinema = new Cinema();
            myCinema.Open();

           
            StandardTicket t1 = new StandardTicket(1, "Inception", 14, "A-5");
            t1.SetPrice(150);

            VIPTicket t2 = new VIPTicket(2, "Avengers", 15, true, 50);
            t2.SetPrice(200);

            myCinema.AddTicket(t1);
            myCinema.AddTicket(t2);
            myCinema.PrintAllTickets();

            myCinema.Close();


            #endregion
        }
    }
}
