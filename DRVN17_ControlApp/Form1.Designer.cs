namespace DRVN17_ControlApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Btn_Refresh = new Button();
            Combo_ComPort = new ComboBox();
            Btn_Connect = new Button();
            SuspendLayout();
            // 
            // Btn_Refresh
            // 
            Btn_Refresh.Location = new Point(139, 12);
            Btn_Refresh.Name = "Btn_Refresh";
            Btn_Refresh.Size = new Size(75, 23);
            Btn_Refresh.TabIndex = 0;
            Btn_Refresh.Text = "Refresh";
            Btn_Refresh.UseVisualStyleBackColor = true;
            Btn_Refresh.Click += Btn_Refresh_Click;
            // 
            // Combo_ComPort
            // 
            Combo_ComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            Combo_ComPort.FormattingEnabled = true;
            Combo_ComPort.Items.AddRange(new object[] { "None" });
            Combo_ComPort.Location = new Point(12, 12);
            Combo_ComPort.Name = "Combo_ComPort";
            Combo_ComPort.Size = new Size(121, 23);
            Combo_ComPort.TabIndex = 1;
            Combo_ComPort.SelectedIndexChanged += Combo_ComPort_SelectedIndexChanged;
            // 
            // Btn_Connect
            // 
            Btn_Connect.Location = new Point(12, 41);
            Btn_Connect.Name = "Btn_Connect";
            Btn_Connect.Size = new Size(75, 23);
            Btn_Connect.TabIndex = 2;
            Btn_Connect.Text = "Connect";
            Btn_Connect.UseVisualStyleBackColor = true;
            Btn_Connect.Click += Btn_Connect_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Btn_Connect);
            Controls.Add(Combo_ComPort);
            Controls.Add(Btn_Refresh);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button Btn_Refresh;
        private ComboBox Combo_ComPort;
        private Button Btn_Connect;
    }
}
