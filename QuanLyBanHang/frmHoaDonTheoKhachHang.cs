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
    public partial class frmHoaDonTheoKhachHang : Form
    {
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daKhachHang = null;
        DataTable dtKhachHang = null;
        SqlDataAdapter daHoaDon = null;
        DataTable dtHoaDon = null;
        public frmHoaDonTheoKhachHang()
        {
            InitializeComponent();
        }

        private void frmHoaDonTheoKhachHang_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(ketnoi);

                // 1. Tải danh sách Khách Hàng đổ vào ComboBox
                daKhachHang = new SqlDataAdapter("SELECT MaKH, TenCty FROM KhachHang", conn);
                dtKhachHang = new DataTable();
                daKhachHang.Fill(dtKhachHang);

                cbKhachHang.DataSource = dtKhachHang;
                cbKhachHang.DisplayMember = "TenCty"; // Chữ hiển thị cho người dùng xem
                cbKhachHang.ValueMember = "MaKH";     // Giá trị ngầm định bên dưới (dùng để truy vấn)
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lấy danh sách Khách Hàng: " + ex.Message);
            }
        }

        private void cbKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Tránh lỗi lúc form vừa khởi động, ComboBox chưa kịp nhận dữ liệu
            if (cbKhachHang.SelectedValue != null && cbKhachHang.SelectedValue is string)
            {
                string maKH = cbKhachHang.SelectedValue.ToString();
                LoadHoaDonTheoKhachHang(maKH);
            }
        }
        // Hàm hỗ trợ load Hóa đơn theo mã KH truyền vào
        private void LoadHoaDonTheoKhachHang(string maKH)
        {
            try
            {
                // 2. Truy vấn lấy Hóa Đơn lọc theo MaKH
                string sql = "SELECT MaHD, MaNV, NgayLapHD FROM HoaDon WHERE MaKH = '" + maKH + "'";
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
