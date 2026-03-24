using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_6
{
    public abstract class Ticket
    {
        public string Movie { get; set; }
        public double Price { get; set; }
        public bool IsBooked { get; private set; }

        protected Ticket(string movie, double price)
        {
            Movie = movie;
            Price = price;
        }

        // Abstract → each ticket calculates differently
        public abstract double CalculateFinalPrice();

        // Virtual → can be overridden
        public virtual string GetTypeName() => "Ticket";

        // Concrete → shared behavior
        public void Book() => IsBooked = true;
        public void Cancel() => IsBooked = false;
    }
    }
