using QuanLyTourDuLich.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace QuanLyTourDuLich.Forms
{
    public partial class frmTuyenDuLich : Form
    {
        private QuanLyTourDbContext _context = new QuanLyTourDbContext();
        private BindingList<QuanLyTuyen> _tuyenList;
        private bool _isAdding = false;
        private int _id;
        private List<string> mien_nam = new List<string>()
                {
                    "Tiền Giang-Bến Tre- An Giang-Cần Thơ",
                    "Vũng Tàu",
                    "Phú Quốc",
                    "Tây Ninh"
                };

        private List<string> mien_bac = new List<string>()
                {
                    "Tràng An-Tam Cốc-Bái Đính-Hoa Lư",
                    "Mộc Châu-Điện Biên-Sapa",
                    "Hà Giang-Cao Bằng",
                    "Ninh Bình-Hạ Long-Sapa",
                    "Vịnh Hạ Long-Hạ Long Park-Bãi Cháy-Yên Tử"
                };

        private List<string> mien_trung = new List<string>()
                {
                    "Quy Nhơn-Phú Yên",
                    "Pleiku-Kontum- Măng Đen",
                    "Hội An-Bà Nà Hills-Núi Thần Tài",
                    "Phan Thiết-Mũi Né",
                    "Quảng Bình-Suối Moọc- Động Thiên Đường"
                };
        public frmTuyenDuLich()
        {
            InitializeComponent();
            cmb_ddDi.DropDownStyle = ComboBoxStyle.DropDown;
            cmb_ddDen.DropDownStyle = ComboBoxStyle.DropDown;
            dataGridView1.CellClick += dataGridView1_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnLuu.Click += btnLuu_Click;
            btnXoa.Click += btnXoa_Click;
            btnHuy.Click += btnHuy_Click;
            btnThoat.Click += btnThoat_Click;
            cmb_ddDi.SelectedIndexChanged += cmb_ddDi_SelectedIndexChanged;
        }

        public frmTuyenDuLich(int id) : this()
        {
            _id = id;
        }

        private void frmTuyenDuLich_Load(object sender, EventArgs e)
        {
            cmb_ddDi.Items.AddRange(new string[]
            {
                "Hồ Chí Minh",
                "Hà Nội",
                "Đà Nẵng"
            });

            dataGridView1.AutoGenerateColumns = false;
            LoadData();
            SetButtonState(false);
            txtMaTuyen.Text = AutoMaTuyen();
            txtMaTuyen.ReadOnly = true;
        }
        private string AutoMaTuyen()
        {
            var list = _context.TuyenDuLich
                .Select(x => x.MaTuyen)
                .Where(x => x.StartsWith("TD"))
                .ToList();

            if (list.Count == 0)
                return "TD0001";

            int max = list
                .Select(x => int.Parse(x.Substring(2)))
                .Max();

            return $"TD{max + 1:0000}";
        }
        private void cmb_ddDi_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmb_ddDen.Items.Clear();
            cmb_ddDen.SelectedIndex = -1;

            if (cmb_ddDi.Text == "Hồ Chí Minh")
                cmb_ddDen.Items.AddRange(mien_nam.ToArray());
            else if (cmb_ddDi.Text == "Hà Nội")
                cmb_ddDen.Items.AddRange(mien_bac.ToArray());
            else if (cmb_ddDi.Text == "Đà Nẵng")
                cmb_ddDen.Items.AddRange(mien_trung.ToArray());
        }
        private void SetButtonState(bool isEditing)
        {
            btnLuu.Enabled = isEditing;
            btnHuy.Enabled = isEditing;

            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing;
            btnXoa.Enabled = !isEditing;
        }
        private void LoadData()
        {
            _tuyenList = new BindingList<QuanLyTuyen>(
            _context.TuyenDuLich.ToList()
                );

            dataGridView1.DataSource = _tuyenList;

        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var tuyen = dataGridView1.Rows[e.RowIndex].DataBoundItem as QuanLyTuyen;

                if (tuyen != null)
                {
                    txtMaTuyen.Text = tuyen.MaTuyen;
                    cmb_ddDi.Text = tuyen.DiemDi;
                    cmb_ddDen.Text = tuyen.DiemDen;
                }
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            QuanLyTuyen t = new QuanLyTuyen
            {
                MaTuyen = txtMaTuyen.Text,
                DiemDi = cmb_ddDi.Text,
                DiemDen = cmb_ddDen.Text
            };

            _context.TuyenDuLich.Add(t);   
            _tuyenList.Add(t);             

            SetButtonState(true);
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            var t = _context.TuyenDuLich
                .FirstOrDefault(x => x.MaTuyen == txtMaTuyen.Text);

            if (t != null)
            {
                t.DiemDi = cmb_ddDi.Text;
                t.DiemDen = cmb_ddDen.Text;

                _context.Entry(t).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }

            dataGridView1.Refresh();
            SetButtonState(true);
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            _context.SaveChanges();
            MessageBox.Show("Đã lưu thành công!");
            SetButtonState(false);
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            var t = _context.TuyenDuLich
                .FirstOrDefault(x => x.MaTuyen == txtMaTuyen.Text);

            if (t != null)
            {
                _context.TuyenDuLich.Remove(t);
                _tuyenList.Remove(t);
            }

            SetButtonState(true);
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            txtMaTuyen.Clear();
            cmb_ddDi.SelectedIndex = -1;
            cmb_ddDi.Text = "";
            SetButtonState(false);

            cmb_ddDen.SelectedIndex = -1;
            cmb_ddDen.Text = "";
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
