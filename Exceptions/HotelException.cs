using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Exceptions
{
    public class HotelException : ApplicationException
    {
        public HotelException(string message) : base(message) { }
    }
}
