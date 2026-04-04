using RentalNet.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalNet.Api
{
    public static class Api
    {
        public static HttpClient client = new HttpClient();
        public static async Task<string> SendNotification(string ip, string message) // TODO: ICON AND SOUND
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Get, $"http://{ip}/notify.ps3mapi?msg={message}&icon=0&snd=5");
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public static async Task<List<string>> GetLocalIPs()
        {
            List<string> localIPs = new List<string>();
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    localIPs.Add(ip.ToString());
                }
            }
            return localIPs;
        }
        public static async Task<PS3> GetPS3Model(string ip)
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Get, $"http://{ip}/cpursx.ps3?/sman.ps3"); // from cpursx.ps3
            var response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                PS3 model = new PS3();
                await SendNotification(ip, "Welcome to RentalNet!");
                model.Network.IPAddress = ip;

                // Parse content to fill other properties
                var doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(content);
                var node = doc.DocumentNode.SelectSingleNode("//div[@id='content']");
                if (node != null)
                {
                    // Temperatures and Fan Speed/Mode
                    var tempnode = node.SelectSingleNode(".//a[@href='/cpursx.ps3?up']");
                    if (tempnode != null)
                    {
                        string tempText = tempnode.InnerText;
                        model.System.CpuTemperature = short.Parse(tempText.Split("CPU: ")[1].Split("°C")[0]);
                        model.System.RsxTemperature = short.Parse(tempText.Split("RSX: ")[1].Split("°C")[0]);
                        model.System.FanSpeedPercent = short.Parse(tempText.Split("FAN: ")[1].Split("%")[0]);
                        model.System.FanMode = tempText.Contains("Auto") ? FanMode.Auto : FanMode.Manual;
                    }
                    // Memory
                    var memnode = node.SelectSingleNode(".//a[contains(text(),'MEM')]");
                    if (memnode != null)
                    {
                        string memText = memnode.InnerText;
                        model.Storage.MemoryUsageKb = long.Parse(memText.Split("MEM: ")[1]);
                    }
                    // Disk Space
                    var disknode = node.SelectSingleNode(".//a[contains(text(),'HDD')]");
                    if (disknode != null)
                    {
                        string memText = disknode.InnerText;
                        model.Storage.DiskFreeSpaceMb = long.Parse(memText.Split("HDD: ")[1]);
                    }
                    // Uptime
                    var uptimenode = node.SelectSingleNode(".//label[@title='Startup']/..");
                    if (uptimenode != null)
                    {
                        string powerText = uptimenode.InnerText;
                        model.System.Uptime = TimeSpan.Parse(powerText.Replace(" ", ""));
                    }
                    // Power Stats
                    var powernode = node.SelectSingleNode(".//img[contains(@src,'power.png')]");
                    if (powernode != null)
                    {
                        string[] powerStatsText = powernode.ParentNode.InnerText.Split("•");
                        model.Power.TotalOnTime = TimeSpan.Parse(powerStatsText[0].Trim().Replace(" ", ""));
                        model.Power.TotalPowerOn = int.Parse(powerStatsText[1].Replace("ON", "").Trim().Replace(" ", "").Replace(",", ""));
                        model.Power.TotalPowerOff = int.Parse(powerStatsText[2].Split("OFF")[0].Trim().Replace(" ", "").Replace(",", ""));
                        model.Power.TotalPowerCrashed = int.Parse(powerStatsText[2].Split("(")[1].Trim().Replace(" ", "").Replace(")", "").Replace(",", ""));
                    }
                    // Firmware and Model Name
                    var firmnode = node.SelectSingleNode(".//a[@href='/setup.ps3']");
                    if (firmnode != null)
                    {
                        model.Hardware.FirmwareVersion = firmnode.InnerText.Split("PSID")[0];
                        var idnode = firmnode.SelectSingleNode("./span");
                        if (idnode != null)
                        {
                            // TODO Model Name by this https://github.com/TeamFAPS/PS-ConsoleId-wiki/blob/master/PS-ConsoleId-wiki.txt
                            var templine = idnode.InnerHtml.Split("<hr>");
                            model.Hardware.PSID = HexToBytes(templine[0].Split(":").Last().Trim());
                            var templine2 = templine[1].Split("<br>");
                            model.Hardware.IDPS = HexToBytes(templine2[0].Split(":").Last().Trim());
                            model.Network.MACAddress = templine2[2].Split(" : ").Last().Split(" ").First();
                            //model.Network.ConnectionType = templine2[2].Split(" ").Last().Trim();
                            model.Network.ConnectionType = ConnectionType.Wireless;
                        }
                    }
                }
                StaticBinding.ConsoleList.Add(new ConsoleMonitor(model));
                return model;
            }
            return null; // Not PS3
        }

        public static byte[] HexToBytes(string hex)
        {
            hex = hex.Replace(" ", "");
            return Enumerable.Range(0, hex.Length / 2)
                .Select(x => Convert.ToByte(hex.Substring(x * 2, 2), 16))
                .ToArray();
        }
    }
}
