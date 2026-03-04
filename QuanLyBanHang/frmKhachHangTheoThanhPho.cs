using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang
{
    public partial class frmKhachHangTheoThanhPho : Form
    {
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daThanhPho = null;
        DataTable dtThanhPho = null;
        SqlDataAdapter daKhachHang = null;
        DataTable dtKhachHang = null;
        public frmKhachHangTheoThanhPho()
        {
            InitializeComponent();
        }

        private void frmKhachHangTheoThanhPho_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(ketnoi);

                // 1. Tải danh sách Thành Phố đổ vào ComboBox
                daThanhPho = new SqlDataAdapter("SELECT ThanhPho, TenThanhPho FROM ThanhPho", conn);
                dtThanhPho = new DataTable();
                daThanhPho.Fill(dtThanhPho);

                cbThanhPho.DataSource = dtThanhPho;
                cbThanhPho.DisplayMember = "TenThanhPho"; // Hiển thị tên thành phố cho dễ đọc
                cbThanhPho.ValueMember = "ThanhPho";      // Lấy mã thành phố (ví dụ HN, HCM) để làm điều kiện lọc
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lấy danh sách Thành Phố: " + ex.Message);
            }
        }

        private void cbThanhPho_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbThanhPho.SelectedValue != null && cbThanhPho.SelectedValue is string)
            {
                string maTP = cbThanhPho.SelectedValue.ToString();
                LoadKhachHangTheoThanhPho(maTP);
            }
        }
        // Hàm truy vấn Khách Hàng thuộc Thành Phố được chọn
        private void LoadKhachHangTheoThanhPho(string maTP)
        {
            try
            {
                // 2. Lấy danh sách Khách Hàng lọc theo Mã Thành Phố
                string sql = "SELECT MaKH, TenCty, DiaChi, DienThoai FROM KhachHang WHERE ThanhPho = '" + maTP + "'";

                daKhachHang = new SqlDataAdapter(sql, conn);
                dtKhachHang = new DataTable();
                daKhachHang.Fill(dtKhachHang);

                dgvKhachHang.DataSource = dtKhachHang;
                dgvKhachHang.AutoResizeColumns();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tải danh sách Khách Hàng: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
