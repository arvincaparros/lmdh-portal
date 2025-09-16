namespace lmdh_portal
{
    partial class Home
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
            components = new System.ComponentModel.Container();
            RegisterBtn = new PictureBox();
            WebApp = new PictureBox();
            pictureBox3 = new PictureBox();
            TopPanel = new Panel();
            panel2 = new Panel();
            MinimizeBtn = new Button();
            MaximizeBtn = new Button();
            CloseBtn = new Button();
            SidePanel = new Panel();
            BottomPanel = new Panel();
            panel1 = new Panel();
            label2 = new Label();
            toolTip1 = new ToolTip(components);
            MainPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)RegisterBtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)WebApp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            TopPanel.SuspendLayout();
            panel2.SuspendLayout();
            SidePanel.SuspendLayout();
            BottomPanel.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // RegisterBtn
            // 
            RegisterBtn.Image = Properties.Resources.register_icon;
            RegisterBtn.Location = new Point(15, 11);
            RegisterBtn.Name = "RegisterBtn";
            RegisterBtn.Size = new Size(80, 80);
            RegisterBtn.SizeMode = PictureBoxSizeMode.Zoom;
            RegisterBtn.TabIndex = 0;
            RegisterBtn.TabStop = false;
            toolTip1.SetToolTip(RegisterBtn, "Registration of Staff and Doctor");
            RegisterBtn.Click += RegisterBtn_Click;
            // 
            // WebApp
            // 
            WebApp.Image = Properties.Resources._9196066;
            WebApp.Location = new Point(15, 107);
            WebApp.Name = "WebApp";
            WebApp.Size = new Size(80, 80);
            WebApp.SizeMode = PictureBoxSizeMode.Zoom;
            WebApp.TabIndex = 1;
            WebApp.TabStop = false;
            toolTip1.SetToolTip(WebApp, "Open Web App");
            WebApp.Click += WebApp_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.R;
            pictureBox3.Location = new Point(15, 205);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(80, 80);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            toolTip1.SetToolTip(pictureBox3, "User Guid");
            // 
            // TopPanel
            // 
            TopPanel.BackColor = Color.FromArgb(11, 46, 81);
            TopPanel.Controls.Add(panel2);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(817, 45);
            TopPanel.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.Controls.Add(MinimizeBtn);
            panel2.Controls.Add(MaximizeBtn);
            panel2.Controls.Add(CloseBtn);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(647, 0);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(0, 0, 8, 0);
            panel2.Size = new Size(170, 45);
            panel2.TabIndex = 0;
            // 
            // MinimizeBtn
            // 
            MinimizeBtn.Dock = DockStyle.Right;
            MinimizeBtn.FlatAppearance.BorderColor = Color.FromArgb(11, 46, 81);
            MinimizeBtn.FlatStyle = FlatStyle.Flat;
            MinimizeBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            MinimizeBtn.ForeColor = SystemColors.ButtonHighlight;
            MinimizeBtn.Location = new Point(75, 0);
            MinimizeBtn.Name = "MinimizeBtn";
            MinimizeBtn.Size = new Size(27, 45);
            MinimizeBtn.TabIndex = 2;
            MinimizeBtn.Text = "➖";
            MinimizeBtn.UseVisualStyleBackColor = true;
            MinimizeBtn.Click += MinimizeBtn_Click;
            // 
            // MaximizeBtn
            // 
            MaximizeBtn.Dock = DockStyle.Right;
            MaximizeBtn.FlatAppearance.BorderColor = Color.FromArgb(11, 46, 81);
            MaximizeBtn.FlatStyle = FlatStyle.Flat;
            MaximizeBtn.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            MaximizeBtn.ForeColor = SystemColors.ButtonHighlight;
            MaximizeBtn.Location = new Point(102, 0);
            MaximizeBtn.Name = "MaximizeBtn";
            MaximizeBtn.Padding = new Padding(0, 0, 0, 2);
            MaximizeBtn.Size = new Size(38, 45);
            MaximizeBtn.TabIndex = 1;
            MaximizeBtn.Text = "🗖";
            MaximizeBtn.UseVisualStyleBackColor = true;
            MaximizeBtn.Click += MaximizeBtn_Click;
            // 
            // CloseBtn
            // 
            CloseBtn.Dock = DockStyle.Right;
            CloseBtn.FlatAppearance.BorderSize = 0;
            CloseBtn.FlatStyle = FlatStyle.Flat;
            CloseBtn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CloseBtn.ForeColor = SystemColors.ButtonHighlight;
            CloseBtn.Location = new Point(140, 0);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(22, 45);
            CloseBtn.TabIndex = 0;
            CloseBtn.Text = "❌";
            CloseBtn.UseVisualStyleBackColor = true;
            CloseBtn.Click += CloseBtn_Click;
            // 
            // SidePanel
            // 
            SidePanel.BackColor = Color.FromArgb(11, 46, 81);
            SidePanel.Controls.Add(pictureBox3);
            SidePanel.Controls.Add(RegisterBtn);
            SidePanel.Controls.Add(WebApp);
            SidePanel.Dock = DockStyle.Left;
            SidePanel.Location = new Point(0, 45);
            SidePanel.Name = "SidePanel";
            SidePanel.Size = new Size(110, 446);
            SidePanel.TabIndex = 4;
            // 
            // BottomPanel
            // 
            BottomPanel.BackColor = SystemColors.InactiveBorder;
            BottomPanel.Controls.Add(panel1);
            BottomPanel.Dock = DockStyle.Bottom;
            BottomPanel.Location = new Point(110, 453);
            BottomPanel.Name = "BottomPanel";
            BottomPanel.Size = new Size(707, 38);
            BottomPanel.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(358, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(349, 38);
            panel1.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(110, 12);
            label2.Name = "label2";
            label2.Size = new Size(233, 15);
            label2.TabIndex = 0;
            label2.Text = "© 2025 [---]. | All right reserve. | Project by:";
            // 
            // MainPanel
            // 
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(110, 45);
            MainPanel.Name = "MainPanel";
            MainPanel.Size = new Size(707, 408);
            MainPanel.TabIndex = 6;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(817, 491);
            Controls.Add(MainPanel);
            Controls.Add(BottomPanel);
            Controls.Add(SidePanel);
            Controls.Add(TopPanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Home";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home";
            WindowState = FormWindowState.Maximized;
            Load += Home_Load;
            ((System.ComponentModel.ISupportInitialize)RegisterBtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)WebApp).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            TopPanel.ResumeLayout(false);
            panel2.ResumeLayout(false);
            SidePanel.ResumeLayout(false);
            BottomPanel.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox RegisterBtn;
        private PictureBox WebApp;
        private PictureBox pictureBox3;
        private Panel TopPanel;
        private Panel SidePanel;
        private Panel BottomPanel;
        private ToolTip toolTip1;
        private Panel MainPanel;
        private Panel panel1;
        private Label label2;
        private Panel panel2;
        private Button CloseBtn;
        private Button MaximizeBtn;
        private Button MinimizeBtn;
    }
}
