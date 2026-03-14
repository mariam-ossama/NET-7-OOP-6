using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NET_7_OOP_5.Classes.Tickets;
using NET_7_OOP_5.Interfaces;
namespace NET_7_OOP_6.Classes.Cinema
{
    internal partial class Cinema: IPrintable
    {
        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = t;
                    return true;
                }
            }

            return false;
        }
    }
}
