using Studens931.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studens931.Classes
{
    internal class ConnectionClass
    {
        public static readonly AppDbContext connect = new AppDbContext();
    }
}
