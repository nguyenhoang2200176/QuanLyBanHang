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
    public partial class DMThanhPho : Form
    {
        // Chuỗi kết nối đúng chuẩn máy bạn
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;
        public DMThanhPho()
        {
            InitializeComponent();
        }

        private void DMThanhPho_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(ketnoi);

                // Lấy con số định danh từ Form1 truyền sang qua thuộc tính Text
                int intDM = Convert.ToInt32(this.Text);

                // Tùy theo con số mà hiển thị dữ liệu bảng tương ứng
                switch (intDM)
                {
                    case 1:
                        lblDanhmucj.Text = "Danh Mục Thành Phố";
                        daTable = new SqlDataAdapter("SELECT ThanhPho, TenThanhPho FROM THANHPHO", conn);
                        break;
                    case 2:
                        lblDanhmucj.Text = "Danh Mục Khách Hàng";
                        daTable = new SqlDataAdapter("SELECT MaKH, TenCty, DiaChi, DienThoai FROM KHACHHANG", conn);
                        break;
                    case 3:
                        lblDanhmucj.Text = "Danh Mục Nhân Viên";
                        daTable = new SqlDataAdapter("SELECT MaNV, Ho, Ten, NgayNV FROM NHANVIEN", conn);
                        break;
                    case 4:
                        lblDanhmucj.Text = "Danh Mục Sản Phẩm";
                        daTable = new SqlDataAdapter("SELECT MaSP, TenSP, DonGia FROM SANPHAM", conn);
                        break;
                    case 5:
                        lblDanhmucj.Text = "Danh Mục Hóa Đơn";
                        daTable = new SqlDataAdapter("SELECT * FROM HoaDon", conn);
                        // Hoặc query chi tiết hơn nếu cần join bảng
                        break;
                    case 6:
                        lblDanhmucj.Text = "Danh Mục Chi Tiết Hóa Đơn";
                        daTable = new SqlDataAdapter("SELECT * FROM ChiTietHoaDon", conn);
                        break;
                }

                // Đổ dữ liệu vào DataTable và hiển thị lên DataGridView
                dtTable = new DataTable();
                dtTable.Clear();
                daTable.Fill(dtTable);

                dataGridView1.DataSource = dtTable;
                dataGridView1.AutoResizeColumns();
            }
            catch (SqlException)
            {
                MessageBox.Show("Không lấy được nội dung trong table. Lỗi rồi!!!");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form xem danh mục
        }
    }
}
