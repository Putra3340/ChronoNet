using ChronoNet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using HtmlAgilityPack;

namespace ChronoNet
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
        public static async Task<PS3Model> GetPS3Model(string ip)
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Get, $"http://{ip}/cpursx.ps3?/sman.ps3"); // from cpursx.ps3
            var response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                PS3Model model = new PS3Model();
                await SendNotification(ip, "PS3 Detected");
                model.IPAddress = ip;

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
                        model.CPU_Temperature = short.Parse(tempText.Split("CPU: ")[1].Split("°C")[0]);
                        model.RSX_Temperature = short.Parse(tempText.Split("RSX: ")[1].Split("°C")[0]);
                        model.FanSpeed = short.Parse(tempText.Split("FAN: ")[1].Split("%")[0]);
                        model.FanMode = tempText.Contains("Auto") ? "Auto" : "Manual";
                    }
                    // Memory
                    var memnode = node.SelectSingleNode(".//a[contains(text(),'MEM')]");
                    if (memnode != null)
                    {
                        string memText = memnode.InnerText;
                        model.MemoryUsage = memText.Split("MEM: ")[1];
                    }
                    // Disk Space
                    var disknode = node.SelectSingleNode(".//a[contains(text(),'HDD')]");
                    if (disknode != null)
                    {
                        string memText = disknode.InnerText;
                        model.DiskFreeSpace = memText.Split("HDD: ")[1];
                    }
                    // Uptime
                    var uptimenode = node.SelectSingleNode(".//label[@title='Startup']/..");
                    if (uptimenode != null)
                    {
                        string powerText = uptimenode.InnerText;
                        model.Uptime = TimeSpan.Parse(powerText.Replace(" ", ""));
                    }
                    // Power Stats
                    var powernode = node.SelectSingleNode(".//img[contains(@src,'power.png')]");
                    if (powernode != null)
                    {
                        string[] powerStatsText = powernode.ParentNode.InnerText.Split("•");
                        model.TotalOnPower = powerStatsText[0].Trim().Replace(" ", "");
                        model.TotalPowerOn = int.Parse(powerStatsText[1].Replace("ON", "").Trim().Replace(" ", "").Replace(",",""));
                        model.TotalPowerOn = int.Parse(powerStatsText[1].Replace("ON", "").Trim().Replace(" ", "").Replace(",", ""));
                        model.TotalPowerOff = int.Parse(powerStatsText[2].Split("OFF")[0].Trim().Replace(" ", "").Replace(",", ""));
                        model.TotalPowerCrashed = int.Parse(powerStatsText[2].Split("(")[1].Trim().Replace(" ", "").Replace(")", "").Replace(",", ""));
                    }
                    // Firmware and Model Name
                    var firmnode = node.SelectSingleNode(".//a[@href='/setup.ps3']");
                    if (firmnode != null)
                    {
                        model.FirmwareVersion = firmnode.InnerText.Split("PSID")[0];
                        var idnode = firmnode.SelectSingleNode("./span");
                        if (idnode != null)
                        {
                            // TODO Model Name by this https://github.com/TeamFAPS/PS-ConsoleId-wiki/blob/master/PS-ConsoleId-wiki.txt
                            var templine = idnode.InnerHtml.Split("<hr>");
                            model.PSID = templine[0].Split(":").Last().Trim();
                            var templine2 = templine[1].Split("<br>");
                            model.IDPS = templine2[0].Split(":").Last().Trim();
                            model.MACAddress = templine2[2].Split(" : ").Last().Split(" ").First();
                            model.ConnectionType = templine2[2].Split(" ").Last().Trim();
                        }
                    }
                }
                return model;
            }
            return null; // Not PS3
        }
    }
}
