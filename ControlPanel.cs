using System.Threading.Tasks;

namespace ChronoNet
{
    public partial class ControlPanel : Form
    {
        private List<Rectangle> rects = new List<Rectangle>();
        public ControlPanel()
        {
            InitializeComponent();
            this.Load += (s, e) => Load_Form();

        }
        public async void Load_Form()
        {
            var localip = await Api.GetLocalIPs();
            cbx_iprange.Items.AddRange(localip.ToArray());
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await Api.SendNotification("192.168.0.108", "PutraRTX");
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            var ip = cbx_iprange.SelectedItem;
            if (ip == null) return;
            ip = ip.ToString().Substring(0, ip.ToString().LastIndexOf('.'));
            for (int i = 1; i <= 254; i++)
            {
                var testip = ip + "." + i;
                textBox1.AppendText($"Scanning : {testip}\r\n");
                var model = await Api.GetPS3Model(testip);
                if (model != null)
                {
                    textBox1.AppendText($"Found PS3 at {testip}\r\n");
                }
            }
        }

    }
}
