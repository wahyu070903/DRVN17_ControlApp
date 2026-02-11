namespace DRVN17_ControlApp
{
    partial class MainForm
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
            TreeNode treeNode11 = new TreeNode("Motor Setting");
            TreeNode treeNode12 = new TreeNode("Input/Output");
            TreeNode treeNode13 = new TreeNode("PID");
            TreeNode treeNode14 = new TreeNode("Communication");
            TreeNode treeNode15 = new TreeNode("Extended");
            TreeNode treeNode16 = new TreeNode("Function Display", new TreeNode[] { treeNode11, treeNode12, treeNode13, treeNode14, treeNode15 });
            TreeNode treeNode17 = new TreeNode("Basic");
            TreeNode treeNode18 = new TreeNode("Gain / Filter");
            TreeNode treeNode19 = new TreeNode("Extended");
            TreeNode treeNode20 = new TreeNode("List Display", new TreeNode[] { treeNode17, treeNode18, treeNode19 });
            Btn_Refresh = new Button();
            Combo_ComPort = new ComboBox();
            Btn_Connect = new Button();
            MenuTree = new TreeView();
            RightContainer = new TableLayoutPanel();
            Btn_Read = new Button();
            Btn_Transfer = new Button();
            SuspendLayout();
            // 
            // Btn_Refresh
            // 
            Btn_Refresh.Location = new Point(12, 39);
            Btn_Refresh.Name = "Btn_Refresh";
            Btn_Refresh.Size = new Size(138, 23);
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
            Combo_ComPort.Size = new Size(138, 23);
            Combo_ComPort.TabIndex = 1;
            Combo_ComPort.SelectedIndexChanged += Combo_ComPort_SelectedIndexChanged;
            // 
            // Btn_Connect
            // 
            Btn_Connect.Location = new Point(12, 68);
            Btn_Connect.Name = "Btn_Connect";
            Btn_Connect.Size = new Size(138, 23);
            Btn_Connect.TabIndex = 2;
            Btn_Connect.Text = "Connect";
            Btn_Connect.UseVisualStyleBackColor = true;
            Btn_Connect.Click += Btn_Connect_Click;
            // 
            // MenuTree
            // 
            MenuTree.Location = new Point(12, 107);
            MenuTree.Name = "MenuTree";
            treeNode11.Name = "MotorSetting";
            treeNode11.Text = "Motor Setting";
            treeNode12.Name = "InputOutput";
            treeNode12.Text = "Input/Output";
            treeNode13.Name = "PID";
            treeNode13.Text = "PID";
            treeNode14.Name = "Communication";
            treeNode14.Text = "Communication";
            treeNode15.Name = "Extended";
            treeNode15.Text = "Extended";
            treeNode16.Name = "FunctionDisplay";
            treeNode16.Text = "Function Display";
            treeNode17.Name = "Basic";
            treeNode17.Text = "Basic";
            treeNode18.Name = "GainFilter";
            treeNode18.Text = "Gain / Filter";
            treeNode19.Name = "Extended";
            treeNode19.Text = "Extended";
            treeNode20.Name = "ListDisplay";
            treeNode20.Text = "List Display";
            MenuTree.Nodes.AddRange(new TreeNode[] { treeNode16, treeNode20 });
            MenuTree.Size = new Size(138, 331);
            MenuTree.TabIndex = 3;
            MenuTree.AfterSelect += MenuTree_AfterSelect;
            // 
            // RightContainer
            // 
            RightContainer.ColumnCount = 1;
            RightContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.5714283F));
            RightContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 71.42857F));
            RightContainer.Location = new Point(156, 41);
            RightContainer.Name = "RightContainer";
            RightContainer.RowCount = 1;
            RightContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            RightContainer.Size = new Size(632, 397);
            RightContainer.TabIndex = 4;
            // 
            // Btn_Read
            // 
            Btn_Read.Location = new Point(156, 12);
            Btn_Read.Name = "Btn_Read";
            Btn_Read.Size = new Size(75, 23);
            Btn_Read.TabIndex = 5;
            Btn_Read.Text = "Read";
            Btn_Read.UseVisualStyleBackColor = true;
            // 
            // Btn_Transfer
            // 
            Btn_Transfer.Location = new Point(237, 11);
            Btn_Transfer.Name = "Btn_Transfer";
            Btn_Transfer.Size = new Size(75, 23);
            Btn_Transfer.TabIndex = 6;
            Btn_Transfer.Text = "Transfer";
            Btn_Transfer.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Btn_Transfer);
            Controls.Add(Btn_Read);
            Controls.Add(Combo_ComPort);
            Controls.Add(MenuTree);
            Controls.Add(RightContainer);
            Controls.Add(Btn_Connect);
            Controls.Add(Btn_Refresh);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button Btn_Refresh;
        private ComboBox Combo_ComPort;
        private Button Btn_Connect;
        private TreeView MenuTree;
        private TableLayoutPanel RightContainer;
        private Button Btn_Read;
        private Button Btn_Transfer;
    }
}
