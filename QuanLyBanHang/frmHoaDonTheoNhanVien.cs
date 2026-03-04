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
    public partial class frmHoaDonTheoNhanVien : Form
    {
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daNhanVien = null;
        DataTable dtNhanVien = null;
        SqlDataAdapter daHoaDon = null;
        DataTable dtHoaDon = null;
        public frmHoaDonTheoNhanVien()
        {
            InitializeComponent();
        }

        private void frmHoaDonTheoNhanVien_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(ketnoi);

                // 1. Tải danh sách Nhân Viên đổ vào ComboBox
                // Mẹo nhỏ: Nối cột Họ và Tên lại với nhau (có dấu cách ở giữa) thành cột ảo tên là HoTen
                daNhanVien = new SqlDataAdapter("SELECT MaNV, (Ho + ' ' + Ten) AS HoTen FROM NhanVien", conn);
                dtNhanVien = new DataTable();
                daNhanVien.Fill(dtNhanVien);

                cbNhanVien.DataSource = dtNhanVien;
                cbNhanVien.DisplayMember = "HoTen"; // Tên hiển thị đầy đủ
                cbNhanVien.ValueMember = "MaNV";    // Mã ẩn bên trong
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lấy danh sách Nhân Viên: " + ex.Message);
            }
        }

        private void cbNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbNhanVien.SelectedValue != null && cbNhanVien.SelectedValue is string)
            {
                string maNV = cbNhanVien.SelectedValue.ToString();
                LoadHoaDonTheoNhanVien(maNV);
            }
        }
        // Hàm truy vấn Hóa đơn do Nhân viên lập
        private void LoadHoaDonTheoNhanVien(string maNV)
        {
            try
            {
                // 2. Lấy Hóa Đơn lọc theo MaNV
                string sql = "SELECT MaHD, MaKH, NgayLapHD FROM HoaDon WHERE MaNV = '" + maNV + "'";

                daHoaDon = new SqlDataAdapter(sql, conn);
                dtHoaDon = new DataTable();
                daHoaDon.Fill(dtHoaDon);

                dgvHoaDon.DataSource = dtHoaDon;
                dgvHoaDon.AutoResizeColumns();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tải danh sách Hóa Đơn: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
