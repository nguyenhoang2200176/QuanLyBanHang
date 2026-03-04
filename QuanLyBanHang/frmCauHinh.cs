using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang
{
    public partial class frmCauHinh : Form
    {
        public frmCauHinh()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtTenCuaHang.Text == "" || txtDiaChi.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin cấu hình!", "Thông báo");
                return;
            }

            // Ở môi trường thực tế, ta sẽ lưu các giá trị này vào file Settings hoặc Database.
            // Ở đây ta làm form mô phỏng:
            MessageBox.Show("Đã lưu cấu hình hệ thống thành công!\n\nTên: " + txtTenCuaHang.Text + "\nĐịa chỉ: " + txtDiaChi.Text, "Thành công");
            this.Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
