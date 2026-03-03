using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_5
{
    internal class Ticket
    {
        private string _movieName;
        

        private decimal _price;

        private decimal _tax = 0.14m;

        public static int ticketCounter;
        private bool _isBooked;

        public bool IsBooked
        {
            get { return _isBooked; }
            set { 
                if(_isBooked==false && value == true)
                {
                    _isBooked = value;
                }else if (_isBooked == true && value == false)
                {
                    _isBooked = value;
                }

            }
        }

        public string MovieName
        {
            get { return _movieName; }
            set
            {
                if (value.Length > 0)
                    _movieName = value;
            }
        }
        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value > 0) _price = value;
            }
        }
        public decimal PriceAfterTax => _price + _price * _tax;

        private int _ticketId;

        public int TicketId
        {
            get { return _ticketId; }
            private set { _ticketId = value; }
        }

        public Ticket(string movieName, decimal price)
        {
            ticketCounter++;
            TicketId = ticketCounter;
            MovieName = movieName;
            Price = price;
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
        
        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} | Booked: {(IsBooked?"Yes":"No")}");
        }
        public void setPrice(decimal price)
        {
            Price = price;
        }
        public void setPrice(decimal price,decimal multiplier)
        {
            Price = price * multiplier;
        }
        public void BookTicket()
        {
            IsBooked = true;
        }
        public void CancelBooking()
        {
            IsBooked = false;
        }
    }
}
