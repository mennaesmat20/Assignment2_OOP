using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2_OOP
{
    internal static class BookingHelper
    {
        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            if (numberOfTickets >= 5)
                return pricePerTicket * numberOfTickets * 0.9;
            else
                return pricePerTicket * numberOfTickets;
        }

        private static int bookingCounter = 0;
        public static string GenerateBookingReference()
        {
            bookingCounter++;
            return $"BK-{bookingCounter}";
        }
    }
}
