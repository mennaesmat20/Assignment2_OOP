using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2_OOP
{
    internal class Ticket
    {
        private static int ticketCounter = 0;
        public int TicketId { get;}
        private string movieName;
        public string MovieName
        {
            get { return movieName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    movieName = value;
                }
            }
        }
        
        private double price;
        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                {
                    price = value;
                }
            }
        }
        public ticketType Type { get; set; }
        public seatLocation Seat { get; set; }
        public double PriceAfterTax { get { return Price * 1.14; } }

        
        public Ticket(string MovieName, ticketType Type, seatLocation Seat, double Price)
        {
            ticketCounter++;
            TicketId = ticketCounter;
            this.MovieName = MovieName;
            this.Type = Type;
            this.Seat = Seat;
            this.Price = Price;
        }
        public Ticket(string MovieName) : this(MovieName, ticketType.Standard, new seatLocation('A', 1), 50.00)
        {
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        public double CalcTotal(double taxPercent)
        {
            double PriceAfterTax = 0;
            PriceAfterTax = Price + (Price * taxPercent / 100);
            return PriceAfterTax;
        }

        public void ApplyDiscount(double discountAmount)
        {
            Console.WriteLine("\n===== After Discount =====");
            Console.WriteLine($"Discount Before : {discountAmount}");
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
            Console.WriteLine($"Discount After  : {discountAmount}");
        }

        public void PrintTicket(double taxPercent)
        {
            Console.WriteLine("\n===== Ticket Info =====");
            Console.WriteLine($"Movie    : {MovieName}");
            Console.WriteLine($"Type     : {Type}");
            Console.WriteLine($"Seat     : {Seat}");
            Console.WriteLine($"Price    : {Price}");
            Console.WriteLine($"Total ({taxPercent}% tax) : {CalcTotal(taxPercent)}");
        }
    }
}
