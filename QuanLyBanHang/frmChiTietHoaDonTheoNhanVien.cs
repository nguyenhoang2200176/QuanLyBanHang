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
    public partial class frmChiTietHoaDonTheoNhanVien : Form
    {
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daNhanVien = null;
        DataTable dtNhanVien = null;
        SqlDataAdapter daChiTiet = null;
        DataTable dtChiTiet = null;
        public frmChiTietHoaDonTheoNhanVien()
        {
            InitializeComponent();
        }

        private void frmChiTietHoaDonTheoNhanVien_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(ketnoi);

                // 1. Tải danh sách Nhân Viên đổ vào ComboBox (Ghép Họ và Tên)
                daNhanVien = new SqlDataAdapter("SELECT MaNV, (Ho + ' ' + Ten) AS HoTen FROM NhanVien", conn);
                dtNhanVien = new DataTable();
                daNhanVien.Fill(dtNhanVien);

                cbNhanVien.DataSource = dtNhanVien;
                cbNhanVien.DisplayMember = "HoTen";
                cbNhanVien.ValueMember = "MaNV";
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
                LoadChiTietTheoNhanVien(maNV);
            }
     
        }
        // Hàm truy vấn Chi Tiết Hóa Đơn do Nhân viên lập
        private void LoadChiTietTheoNhanVien(string maNV)
        {
            try
            {
                // 2. INNER JOIN 3 bảng để lấy Mã HD, Ngày Lập, Tên SP và Số Lượng
                string sql = "SELECT HoaDon.MaHD, HoaDon.NgayLapHD, SanPham.TenSP, ChiTietHoaDon.SoLuong " +
                             "FROM HoaDon " +
                             "INNER JOIN ChiTietHoaDon ON HoaDon.MaHD = ChiTietHoaDon.MaHD " +
                             "INNER JOIN SanPham ON ChiTietHoaDon.MaSP = SanPham.MaSP " +
                             "WHERE HoaDon.MaNV = '" + maNV + "'";

                daChiTiet = new SqlDataAdapter(sql, conn);
                dtChiTiet = new DataTable();
                daChiTiet.Fill(dtChiTiet);

                dgvChiTietHoaDon.DataSource = dtChiTiet;
                dgvChiTietHoaDon.AutoResizeColumns();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
