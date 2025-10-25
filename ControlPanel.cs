using System.Threading.Tasks;

namespace ChronoNet
{
    public partial class ControlPanel : Form
    {
        public ControlPanel()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await Api.SendNotification("192.168.0.108", "PutraRTX");
        }
        private async void button2_Click(object sender, EventArgs e)
        {
            var a = await Api.GetLocalIPs();
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            var model = await Api.GetPS3Model("192.168.0.108");
                }
    }
}
