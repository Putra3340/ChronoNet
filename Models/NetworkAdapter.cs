using System;
using System.Collections.Generic;
using System.Text;

namespace RentalNet.Models
{
    public class NetworkAdapter
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Gateway { get; set; }

        public string Display => $"{Name} ({Gateway})";
    }
}
