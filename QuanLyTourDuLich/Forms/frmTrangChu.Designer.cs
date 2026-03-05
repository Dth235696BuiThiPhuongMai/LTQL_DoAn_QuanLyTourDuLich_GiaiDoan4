namespace QuanLyTourDuLich.Forms
{
    partial class frmTrangChu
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTrangChu));
            panelLogin = new Panel();
            lbUser = new Label();
            lbPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            menuStrip1 = new MenuStrip();
            quảnLýTuyếnDuLịchToolStripMenuItem = new ToolStripMenuItem();
            quảnToolStripMenuItem = new ToolStripMenuItem();
            quảnLýChuyếnĐiToolStripMenuItem = new ToolStripMenuItem();
            quảnLýĐặtVéToolStripMenuItem = new ToolStripMenuItem();
            quảnLýKháchToolStripMenuItem = new ToolStripMenuItem();
            quảnLýNhânViênToolStripMenuItem = new ToolStripMenuItem();
            quảnLýDoanhThuToolStripMenuItem = new ToolStripMenuItem();
            panelTop = new Panel();
            lblRole = new Label();
            btnLogout = new Button();
            panelMain = new Panel();
            dgv = new DataGridView();
            pbHome = new PictureBox();
            panelLogin.SuspendLayout();
            menuStrip1.SuspendLayout();
            panelTop.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbHome).BeginInit();
            SuspendLayout();
            // 
            // panelLogin
            // 
            panelLogin.Controls.Add(btnLogin);
            panelLogin.Controls.Add(txtPassword);
            panelLogin.Controls.Add(txtUsername);
            panelLogin.Controls.Add(lbPassword);
            panelLogin.Controls.Add(lbUser);
            panelLogin.Dock = DockStyle.Right;
            panelLogin.Location = new Point(482, 0);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(496, 594);
            panelLogin.TabIndex = 1;
            // 
            // lbUser
            // 
            lbUser.AutoSize = true;
            lbUser.Location = new Point(79, 18);
            lbUser.Name = "lbUser";
            lbUser.Size = new Size(47, 25);
            lbUser.TabIndex = 0;
            lbUser.Text = "User";
            // 
            // lbPassword
            // 
            lbPassword.AutoSize = true;
            lbPassword.Location = new Point(79, 70);
            lbPassword.Name = "lbPassword";
            lbPassword.Size = new Size(87, 25);
            lbPassword.TabIndex = 1;
            lbPassword.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(183, 18);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(213, 31);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(183, 64);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(213, 31);
            txtPassword.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(239, 117);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(104, 47);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            menuStrip1.Dock = DockStyle.None;
            menuStrip1.Font = new Font("Segoe UI", 14F, FontStyle.Italic, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { quảnLýTuyếnDuLịchToolStripMenuItem });
            menuStrip1.Location = new Point(8, 7);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(167, 46);
            menuStrip1.TabIndex = 5;
            menuStrip1.Text = "menuStrip1";
            // 
            // quảnLýTuyếnDuLịchToolStripMenuItem
            // 
            quảnLýTuyếnDuLịchToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { quảnToolStripMenuItem, quảnLýChuyếnĐiToolStripMenuItem, quảnLýĐặtVéToolStripMenuItem, quảnLýKháchToolStripMenuItem, quảnLýNhânViênToolStripMenuItem, quảnLýDoanhThuToolStripMenuItem });
            quảnLýTuyếnDuLịchToolStripMenuItem.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            quảnLýTuyếnDuLịchToolStripMenuItem.Name = "quảnLýTuyếnDuLịchToolStripMenuItem";
            quảnLýTuyếnDuLịchToolStripMenuItem.Size = new Size(159, 42);
            quảnLýTuyếnDuLịchToolStripMenuItem.Text = "Trang Chủ";
            // 
            // quảnToolStripMenuItem
            // 
            quảnToolStripMenuItem.Name = "quảnToolStripMenuItem";
            quảnToolStripMenuItem.Size = new Size(410, 46);
            quảnToolStripMenuItem.Text = "Quản Lý Tuyến Du Lịch";
            // 
            // quảnLýChuyếnĐiToolStripMenuItem
            // 
            quảnLýChuyếnĐiToolStripMenuItem.Name = "quảnLýChuyếnĐiToolStripMenuItem";
            quảnLýChuyếnĐiToolStripMenuItem.Size = new Size(410, 46);
            quảnLýChuyếnĐiToolStripMenuItem.Text = "Quản Lý Chuyến Đi";
            // 
            // quảnLýĐặtVéToolStripMenuItem
            // 
            quảnLýĐặtVéToolStripMenuItem.Name = "quảnLýĐặtVéToolStripMenuItem";
            quảnLýĐặtVéToolStripMenuItem.Size = new Size(410, 46);
            quảnLýĐặtVéToolStripMenuItem.Text = "Quản Lý Đặt Vé";
            // 
            // quảnLýKháchToolStripMenuItem
            // 
            quảnLýKháchToolStripMenuItem.Name = "quảnLýKháchToolStripMenuItem";
            quảnLýKháchToolStripMenuItem.Size = new Size(410, 46);
            quảnLýKháchToolStripMenuItem.Text = "Quản Lý Khách Hàng";
            // 
            // quảnLýNhânViênToolStripMenuItem
            // 
            quảnLýNhânViênToolStripMenuItem.Name = "quảnLýNhânViênToolStripMenuItem";
            quảnLýNhânViênToolStripMenuItem.Size = new Size(410, 46);
            quảnLýNhânViênToolStripMenuItem.Text = "Quản Lý Nhân Viên";
            // 
            // quảnLýDoanhThuToolStripMenuItem
            // 
            quảnLýDoanhThuToolStripMenuItem.Name = "quảnLýDoanhThuToolStripMenuItem";
            quảnLýDoanhThuToolStripMenuItem.Size = new Size(410, 46);
            quảnLýDoanhThuToolStripMenuItem.Text = "Quản Lý Doanh Thu";
            // 
            // panelTop
            // 
            panelTop.Controls.Add(btnLogout);
            panelTop.Controls.Add(lblRole);
            panelTop.Dock = DockStyle.Right;
            panelTop.Location = new Point(225, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(257, 594);
            panelTop.TabIndex = 8;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(16, 28);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(0, 25);
            lblRole.TabIndex = 6;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(133, 17);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(104, 47);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(dgv);
            panelMain.Controls.Add(panelTop);
            panelMain.Controls.Add(menuStrip1);
            panelMain.Controls.Add(panelLogin);
            panelMain.Controls.Add(pbHome);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(978, 594);
            panelMain.TabIndex = 6;
            // 
            // dgv
            // 
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(228, 172);
            dgv.Name = "dgv";
            dgv.RowHeadersWidth = 62;
            dgv.Size = new Size(747, 419);
            dgv.TabIndex = 9;
            // 
            // pbHome
            // 
            pbHome.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbHome.Image = (Image)resources.GetObject("pbHome.Image");
            pbHome.Location = new Point(6, 64);
            pbHome.Name = "pbHome";
            pbHome.Size = new Size(966, 529);
            pbHome.SizeMode = PictureBoxSizeMode.StretchImage;
            pbHome.TabIndex = 10;
            pbHome.TabStop = false;
            // 
            // frmTrangChu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 594);
            Controls.Add(panelMain);
            Name = "frmTrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmTrangChu";
            Load += frmTrangChu_Load;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbHome).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLogin;
        private Button btnLogin;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label lbPassword;
        private Label lbUser;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem quảnLýTuyếnDuLịchToolStripMenuItem;
        private ToolStripMenuItem quảnToolStripMenuItem;
        private ToolStripMenuItem quảnLýChuyếnĐiToolStripMenuItem;
        private ToolStripMenuItem quảnLýĐặtVéToolStripMenuItem;
        private ToolStripMenuItem quảnLýKháchToolStripMenuItem;
        private ToolStripMenuItem quảnLýNhânViênToolStripMenuItem;
        private ToolStripMenuItem quảnLýDoanhThuToolStripMenuItem;
        private Panel panelTop;
        private Button btnLogout;
        private Label lblRole;
        private Panel panelMain;
        private DataGridView dgv;
        private PictureBox pbHome;
    }
}