using System.IO.Ports;

namespace DRVN17_ControlApp
{
    public partial class Form1 : Form
    {
        public Form1()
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
    }
}
