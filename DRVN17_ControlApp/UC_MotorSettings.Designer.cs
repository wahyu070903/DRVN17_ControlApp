namespace DRVN17_ControlApp
{
    partial class UC_MotorSettings
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            comboBox1 = new ComboBox();
            groupBox1 = new GroupBox();
            label6 = new Label();
            MinSpeed = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            MaxSpeed = new TextBox();
            comboBox2 = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "300mA Motor", "400mA Motor", "500mA Motor", "600mA Motor", "700mA Motor", "800mA Motor", "1.0A Motor", "1.2A Motor", "1.5A Motor", "1.7A Motor", "2.0A Motor" });
            comboBox1.Location = new Point(6, 47);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(201, 23);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(MinSpeed);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(MaxSpeed);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.ForeColor = SystemColors.MenuHighlight;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(234, 226);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Motor Parameter";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ControlText;
            label6.Location = new Point(148, 173);
            label6.Name = "label6";
            label6.Size = new Size(23, 15);
            label6.TabIndex = 9;
            label6.Text = "rps";
            // 
            // MinSpeed
            // 
            MinSpeed.Location = new Point(82, 170);
            MinSpeed.MaxLength = 5;
            MinSpeed.Name = "MinSpeed";
            MinSpeed.Size = new Size(60, 23);
            MinSpeed.TabIndex = 8;
            MinSpeed.KeyPress += MinSpeed_KeyPress;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ControlText;
            label5.Location = new Point(6, 173);
            label5.Name = "label5";
            label5.Size = new Size(63, 15);
            label5.TabIndex = 7;
            label5.Text = "Min Speed";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ControlText;
            label4.Location = new Point(148, 139);
            label4.Name = "label4";
            label4.Size = new Size(23, 15);
            label4.TabIndex = 6;
            label4.Text = "rps";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(6, 139);
            label3.Name = "label3";
            label3.Size = new Size(65, 15);
            label3.TabIndex = 5;
            label3.Text = "Max Speed";
            label3.Click += label3_Click;
            // 
            // MaxSpeed
            // 
            MaxSpeed.Location = new Point(82, 136);
            MaxSpeed.MaxLength = 5;
            MaxSpeed.Name = "MaxSpeed";
            MaxSpeed.Size = new Size(60, 23);
            MaxSpeed.TabIndex = 2;
            MaxSpeed.TextChanged += MaxSpeed_TextChanged;
            MaxSpeed.KeyPress += MaxSpeed_KeyPress;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Forward", "Reverse" });
            comboBox2.Location = new Point(6, 102);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(201, 23);
            comboBox2.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(6, 84);
            label2.Name = "label2";
            label2.Size = new Size(136, 15);
            label2.TabIndex = 3;
            label2.Text = "Motor Direction (*MDIR)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(6, 29);
            label1.Name = "label1";
            label1.Size = new Size(130, 15);
            label1.TabIndex = 2;
            label1.Text = "Motor Rating (*MRATE)";
            // 
            // UC_MotorSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Name = "UC_MotorSettings";
            Size = new Size(636, 401);
            Load += UC_MotorSettings_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboBox1;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private ComboBox comboBox2;
        private TextBox MaxSpeed;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox MinSpeed;
    }
}
