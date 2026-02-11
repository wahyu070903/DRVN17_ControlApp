using System.IO.Ports;
using System.Windows;
using System.Windows.Forms;

namespace DRVN17_ControlApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Combo_ComPort.Items.Clear();
            var ports = SerialPort.GetPortNames()
                      .OrderBy(p => int.Parse(p.Replace("COM", "")))
                      .ToArray();
            Combo_ComPort.Items.AddRange(ports);
            if (ports.Length > 0)
                Combo_ComPort.SelectedIndex = 0;

        }

        private void Btn_Refresh_Click(object sender, EventArgs e)
        {
            Combo_ComPort.Items.Clear();
            var ports = SerialPort.GetPortNames()
                      .OrderBy(p => int.Parse(p.Replace("COM", "")))
                      .ToArray();
            Combo_ComPort.Items.AddRange(ports);

            if (Combo_ComPort.Items.Count > 0)
                Combo_ComPort.SelectedIndex = 0;
        }
        private void Combo_ComPort_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Btn_Connect_Click(object sender, EventArgs e)
        {
            var selectedPort = Combo_ComPort.SelectedItem as string;

            if (!string.IsNullOrEmpty(selectedPort))
            {
                MessageBox.Show("Selected: " + selectedPort);
            }
        }
        private void LoadUserControl(UserControl uc)
        {
            RightContainer.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            RightContainer.Controls.Add(uc);
        }
        private void MenuTree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var selectedNode = e.Node.Name;
            if (selectedNode != null)
            {
                switch (selectedNode)
                {
                    case "MotorSetting":
                        LoadUserControl(new UC_MotorSettings());
                        MessageBox.Show("Hello");
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
