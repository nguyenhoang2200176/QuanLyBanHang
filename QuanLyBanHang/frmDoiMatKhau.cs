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
    public partial class frmDoiMatKhau : Form
    {
        // Chuỗi kết nối đúng với ảnh của bạn
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {

        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng có nhập đủ thông tin không
            if (txtUser.Text == "" || txtPassCu.Text == "" || txtPassMoi.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            SqlConnection conn = new SqlConnection(ketnoi);
            try
            {
                conn.Open();
                // 1. Kiểm tra Tài khoản và Mật khẩu cũ có khớp trong Database không
                string sqlCheck = "SELECT COUNT(*) FROM thanhvien WHERE Username = '" + txtUser.Text + "' AND Matkhau = '" + txtPassCu.Text + "'";
                SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn);

                int kq = (int)cmdCheck.ExecuteScalar(); // Lấy số lượng tài khoản khớp

                if (kq > 0)
                {
                    // 2. Nếu khớp, thực hiện lệnh UPDATE để đổi mật khẩu mới
                    string sqlUpdate = "UPDATE thanhvien SET Matkhau = '" + txtPassMoi.Text + "' WHERE Username = '" + txtUser.Text + "'";
                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn);
                    cmdUpdate.ExecuteNonQuery();

                    MessageBox.Show("Đổi mật khẩu thành công!");
                    this.Close(); // Đóng form
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu cũ không đúng!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
