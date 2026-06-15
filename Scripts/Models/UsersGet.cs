using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrokerApp.Scripts.Models
{
    public struct UsersGet
    {
        public string Password { get; set; }
        public int Role { get; set; }
    }
}
