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
            var model = await Api.GetPS3Model("192.168.0.108");
            for (int i = 0; i < 5; i++)
            {
                var rect = new Panel();
                rect.BackColor = Color.CornflowerBlue;
                rect.Size = new Size(50, 30);
                rect.Location = new Point(20 + i * 60, 50);
                this.Controls.Add(rect);
            }
        }

    }
}
