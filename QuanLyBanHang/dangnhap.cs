using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyBanHang
{
    public partial class dangnhap : Form
    {
       
        SqlConnection conn = null;

        // Chuỗi kết nối đã được sửa lại theo đúng tên Server và dùng Windows Authentication của máy bạn
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";

        public dangnhap()
        {
            InitializeComponent();
        }

        private void dangnhap_Load(object sender, EventArgs e)
        {
            // Khởi tạo đối tượng kết nối khi load form
            conn = new SqlConnection(ketnoi);
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string tk = txtUser.Text;
                string mk = txtPassword.Text;

                string sql = "Select * from thanhvien where Username='" + tk + "' and Matkhau='" + mk + "'";

                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader da = cmd.ExecuteReader();

                if (da.Read() == true)
                {
                    MessageBox.Show("Đăng nhập thành công");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Bạn nhập sai username hoặc password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi;
            traloi = MessageBox.Show("Bạn có chắc muốn thoát không?", "Trả lời", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (traloi == DialogResult.OK)
            {
                Application.Exit();
            }
        }
    }
}
