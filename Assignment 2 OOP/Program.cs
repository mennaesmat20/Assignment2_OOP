using System.Diagnostics.Metrics;

namespace Assignment_2_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part1
            #region Q1
            /*
             A- 1) Owner and Balance are public fields, so anyone can change them directly.
                2) The Withdraw method has no validation and may allow withdrawing more than the balance.

             B- 1) Make the fields private and Use public properties to control access them.
                2) Add validation inside the Withdraw method like amount <= balance.

             C- Because it breaks encapsulation and allows uncontrolled modification of data.
            */
            #endregion
            #region Q2
            /*
               A field : Make direct data storage , no validation logic , Breaks encapsulation.
               A property : is used in controlled access , validation logic , Encapsulates the data.
               Yes, a property can contain logic.

               public decimal TotalPrice
               {
                  get { return quantity * unitPrice; }
               }
            */
            #endregion
            #region Q3
            /*
               A- Indexer , lets an object be accessed using array-like syntax ([]), just like lists or arrays.
               B- It will throw an exception like IndexOutOfRangeException.
                  use validation :
                    if (index >= 0 && index < names.Length)
                    names[index] = value;
               C- yes , a class can have multiple indexers with different parameter types or counts like int index , string name
            */
            #endregion
            #region Q4
            /*
              A- static field belongs to the class itself, not to objects.
                 TotalOrders is shared between all objects.
                 Item belongs to each object separately.
              B- No, Because Item is a non-static field and belongs to objects, not the class.
            */
            #endregion
            #endregion

            #region Part2

            Cinema cinema = new Cinema();

            Console.WriteLine("========== Ticket Booking ==========");

            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Enter data for Ticket {i+1}: ");

                Console.Write("\nMovie Name: ");
                string movie = Console.ReadLine();

                Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
                int type = int.Parse(Console.ReadLine());

                Console.Write("Seat Row (A-Z): ");
                char row = char.Parse(Console.ReadLine());

                Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                Ticket ticket = new Ticket(movie, (ticketType)type, new seatLocation(row, number), price);
                cinema.AddTicket(ticket);
            }

            Console.WriteLine("==========   All Tickets ==========");

            for (int i = 0; i < 3; i++)
            {
                Ticket ticket = cinema[i];
                if (ticket != null)
                    Console.WriteLine($"Ticket #{ticket.TicketId} | {ticket.MovieName} | {ticket.Type} | Seat: {ticket.Seat} | Price: {ticket.Price} EGP | After Tax: {ticket.PriceAfterTax} EGP");
            }

            Console.WriteLine("========== Search by Movie ==========");

            Console.Write("Enter movie name to search: ");
            string searchMovie = Console.ReadLine();

            Ticket foundTicket = cinema.getMovieByMovieName(searchMovie);

            if (foundTicket != null)
                Console.WriteLine($"Found: Ticket #{foundTicket.TicketId} | {foundTicket.MovieName} | {foundTicket.Type} | Seat: {foundTicket.Seat} | Price: {foundTicket.Price} EGP");
            else
                Console.WriteLine("not found");

            int totalTickets = Ticket.GetTotalTicketsSold();
            Console.WriteLine($"Total Tickets Sold: {totalTickets}");

            Console.WriteLine("BookingReference 1 : " + BookingHelper.GenerateBookingReference());
            Console.WriteLine("BookingReference 2 : " + BookingHelper.GenerateBookingReference());

            double groupDiscount = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine($"Group discount : {groupDiscount}");
            #endregion
        }
    }
}
