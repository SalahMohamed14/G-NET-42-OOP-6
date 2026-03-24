using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_6
{
   
        public static class TicketExtensions
        {
            // Receipt
            public static string GetReceipt(this Ticket t)
            {
                return $@"
========== RECEIPT ==========
Movie    : {t.Movie}
Type     : {t.GetTypeName()}
Price    : {t.Price}
Final    : {t.CalculateFinalPrice():F2}
Status   : {(t.IsBooked ? "Booked" : "Not Booked")}
=============================";
            }

            // Total Revenue
            public static double TotalRevenue(this Ticket[] tickets)
            {
                double total = 0;
                foreach (var t in tickets)
                    total += t.CalculateFinalPrice();

                return total;
            }
        }
}
