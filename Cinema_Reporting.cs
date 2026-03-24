using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_6
{
    public partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine("\n--- All Tickets (from Cinema.Reporting) ---");

            int i = 1;
            foreach (var t in tickets)
            {
                Console.WriteLine(
                    $"[Ticket #{i++}] {t.Movie} | {t.GetTypeName()} | Price: {t.Price} | Final: {t.CalculateFinalPrice():F2} | Booked: {t.IsBooked}"
                );
            }
        }

        public void Open()
        {
            Console.WriteLine("=== Cinema Opened ===");
            Console.WriteLine("Projector ON");
        }

        public void Close()
        {
            Console.WriteLine("\nProjector OFF");
            Console.WriteLine("=== Cinema Closed ===");
        }
    }
}
