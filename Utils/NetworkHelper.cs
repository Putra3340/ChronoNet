using RentalNet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;

namespace RentalNet.Utils
{
    public static class NetworkHelper
    {
        public static List<NetworkAdapter> GetAdapters()
        {
            return NetworkInterface
                .GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up)
                .Select(n =>
                {
                    var props = n.GetIPProperties();

                    var gateway = props.GatewayAddresses
                        .FirstOrDefault(g => g.Address != null)?
                        .Address
                        .ToString() ?? "No Gateway";

                    return new NetworkAdapter
                    {
                        Name = n.Name,
                        Description = n.Description,
                        Gateway = gateway
                    };
                })
                .ToList();
        }
    }
}
