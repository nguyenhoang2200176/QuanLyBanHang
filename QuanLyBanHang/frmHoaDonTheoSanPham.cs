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
    public partial class frmHoaDonTheoSanPham : Form
    {
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daSanPham = null;
        DataTable dtSanPham = null;
        SqlDataAdapter daHoaDon = null;
        DataTable dtHoaDon = null;
        public frmHoaDonTheoSanPham()
        {
            InitializeComponent();
        }

        private void frmHoaDonTheoSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(ketnoi);

                // 1. Tải danh sách Sản Phẩm đổ vào ComboBox
                daSanPham = new SqlDataAdapter("SELECT MaSP, TenSP FROM SanPham", conn);    
                dtSanPham = new DataTable();
                daSanPham.Fill(dtSanPham);

                cbSanPham.DataSource = dtSanPham;
                cbSanPham.DisplayMember = "TenSP"; // Tên hiển thị ra ngoài
                cbSanPham.ValueMember = "MaSP";    // Mã ẩn bên trong để truy vấn
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lấy danh sách Sản Phẩm: " + ex.Message);
            }
        }

        private void cbSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSanPham.SelectedValue != null && cbSanPham.SelectedValue is string)
            {
                string maSP = cbSanPham.SelectedValue.ToString();
                LoadHoaDonTheoSanPham(maSP);
            }
        }
        // Hàm truy vấn Hóa đơn chứa Sản phẩm được chọn
        private void LoadHoaDonTheoSanPham(string maSP)
        {
            try
            {
                // 2. Dùng INNER JOIN để lấy thông tin Hóa Đơn dựa vào Mã SP trong bảng Chi Tiết
                string sql = "SELECT HoaDon.MaHD, HoaDon.NgayLapHD, HoaDon.MaKH, ChiTietHoaDon.SoLuong " +
                             "FROM ChiTietHoaDon INNER JOIN HoaDon ON ChiTietHoaDon.MaHD = HoaDon.MaHD " +
                             "WHERE ChiTietHoaDon.MaSP = '" + maSP + "'";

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
