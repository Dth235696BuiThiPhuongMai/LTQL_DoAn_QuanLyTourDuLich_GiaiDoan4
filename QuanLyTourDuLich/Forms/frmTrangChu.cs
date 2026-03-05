using QuanLyTourDuLich.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTourDuLich.Forms
{

    public partial class frmTrangChu : Form
    {
        QuanLyTourDbContext context = new QuanLyTourDbContext();

        public frmTrangChu()
        {


            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            quảnToolStripMenuItem.Click += quảnToolStripMenuItem_Click;
            quảnLýChuyếnĐiToolStripMenuItem.Click += quảnLýChuyếnĐiToolStripMenuItem_Click;
            quảnLýĐặtVéToolStripMenuItem.Click += quảnLýĐặtVéToolStripMenuItem_Click;
            quảnLýKháchToolStripMenuItem.Click += quảnLýKháchToolStripMenuItem_Click;
            quảnLýNhânViênToolStripMenuItem.Click += quảnLýNhânViênToolStripMenuItem_Click;
            quảnLýDoanhThuToolStripMenuItem.Click += quảnLýDoanhThuToolStripMenuItem_Click;
            btnLogin.Click += btnLogin_Click_1;
            btnLogout.Click += btnLogout_Click_1;
            dgv.CellClick += dgv_CellClick;



        }

        private void quảnLýTuyếnDuLịchToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private bool daDangNhap = false;

        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            daDangNhap = false;
            menuStrip1.Enabled = false;
            panelTop.Visible = false;
            dgv.Visible = false;   // Ẩn bảng
            pbHome.Visible = true; // Hiện ảnh

            txtPassword.UseSystemPasswordChar = true;
            
        }
        private void frmTrangChu_Resize(object sender, EventArgs e)
        {
           
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

        }
        void PhanQuyen(int quyen)
        {
            if (quyen == 0) // Nhân viên
            {
                quảnLýNhânViênToolStripMenuItem.Enabled = false;
                quảnLýDoanhThuToolStripMenuItem.Enabled = false;
            }
            else // Quản lý
            {
                quảnLýNhânViênToolStripMenuItem.Enabled = true;
                quảnLýDoanhThuToolStripMenuItem.Enabled = true;
            }
        }
        bool KiemTraDangNhap(string tenForm)
        {
            if (!daDangNhap)
            {
                MessageBox.Show("Vui lòng đăng nhập để truy cập " + tenForm);
                return false;
            }
            return true;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

        }
        void OpenChildForm(Form childForm)
        {
            panelMain.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMain.Controls.Add(childForm);
            childForm.Show();
        }
        private void quảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap("Quản lý tuyến du lịch"))
                return;

            LoadTuyenDuLich();
        }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "ChiTiet")
            {
                int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["ID"].Value);

                frmTuyenDuLich frm = new frmTuyenDuLich(id);
                frm.ShowDialog();

                LoadTuyenDuLich(); // reload lại
            }
        }
        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            var user = context.TaiKhoan
                .FirstOrDefault(x => x.TenDangNhap == txtUsername.Text
                                  && x.MatKhau == txtPassword.Text);

            if (user != null)
            {
                MessageBox.Show("Đăng nhập thành công");
                daDangNhap = true;

                panelLogin.Visible = false;
                panelTop.Visible = true;
                menuStrip1.Enabled = true;
                panelTop.BringToFront();

                PhanQuyen(user.Quyen);

                if (user.Quyen == 0)
                    lblRole.Text = "Nhân viên";
                else
                    lblRole.Text = "Quản lý";

                lblRole.Visible = true;

                quảnLýTuyếnDuLịchToolStripMenuItem.ShowDropDown();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
            }

        }

        void LoadTuyenDuLich()
        {
            pbHome.Visible = false;   // Ẩn ảnh
            dgv.Visible = true;       // Hiện bảng

            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;

            dgv.DataSource = context.TuyenDuLich.ToList();

            // Nếu chưa có cột ChiTiet thì thêm
            if (!dgv.Columns.Contains("ChiTiet"))
            {
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                btn.Name = "ChiTiet";
                btn.HeaderText = "Thao tác";
                btn.Text = "Chi tiết";
                btn.UseColumnTextForButtonValue = true;

                dgv.Columns.Add(btn);
            }
        }
        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            daDangNhap = false;

            panelTop.Visible = false;
            panelLogin.Visible = true;
            menuStrip1.Enabled = false;
            panelLogin.BringToFront();


            txtUsername.Clear();
            txtPassword.Clear();

        }
        private void quảnLýChuyếnĐiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap("Quản lý chuyến đi")) return;
            OpenChildForm(new frmChuyenDi());
        }

        private void quảnLýĐặtVéToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap("Quản lý đặt vé")) return;
            OpenChildForm(new frmDatVe());
        }

        private void quảnLýKháchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap("Quản lý khách hàng")) return;
            OpenChildForm(new frmKhachHang());
        }

        private void quảnLýNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap("Quản lý nhân viên")) return;
            OpenChildForm(new frmNhanVien());
        }

        private void quảnLýDoanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDangNhap("Quản lý doanh thu")) return;
            OpenChildForm(new frmThongKe());
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
