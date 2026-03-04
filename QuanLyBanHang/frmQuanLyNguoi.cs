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
    public partial class frmQuanLyNguoi : Form
    {
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daNguoiDung = null;
        DataTable dtNguoiDung = null;
        bool Them;
        public frmQuanLyNguoi()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                // Lấy dữ liệu từ bảng thanhvien
                daNguoiDung = new SqlDataAdapter("SELECT Username, Matkhau FROM thanhvien", conn);
                dtNguoiDung = new DataTable();
                dtNguoiDung.Clear();
                daNguoiDung.Fill(dtNguoiDung);

                dgvNguoiDung.DataSource = dtNguoiDung;
                dgvNguoiDung.AutoResizeColumns();

                this.txtUser.ResetText();
                this.txtPass.ResetText();

                this.btnLuu.Enabled = false;
                this.btnHuybo.Enabled = false;
                this.panel1.Enabled = false;

                this.btnThem.Enabled = true;
                this.btnSua.Enabled = true;
                this.btnXoa.Enabled = true;
                this.btnThoat.Enabled = true;
            }
            catch (SqlException)
            {
                MessageBox.Show("Không lấy được dữ liệu tài khoản!");
            }
        }
        private void frmQuanLyNguoi_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Them = true;
            this.txtUser.ResetText();
            this.txtPass.ResetText();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtUser.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;
            this.panel1.Enabled = true;

            int r = dgvNguoiDung.CurrentCell.RowIndex;
            this.txtUser.Text = dgvNguoiDung.Rows[r].Cells[0].Value.ToString();
            this.txtPass.Text = dgvNguoiDung.Rows[r].Cells[1].Value.ToString();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            // Khóa tên đăng nhập, chỉ cho phép sửa mật khẩu
            this.txtUser.Enabled = false;
            this.txtPass.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!");
                    return;
                }

                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                if (Them)
                {
                    cmd.CommandText = "Insert Into thanhvien (Username, Matkhau) Values('" + this.txtUser.Text + "', '" + this.txtPass.Text + "')";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm tài khoản mới!");
                }
                else
                {
                    int r = dgvNguoiDung.CurrentCell.RowIndex;
                    string strUser = dgvNguoiDung.Rows[r].Cells[0].Value.ToString();

                    cmd.CommandText = "Update thanhvien Set Matkhau = '" + this.txtPass.Text + "' Where Username = '" + strUser + "'";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã cập nhật mật khẩu!");
                }

                LoadData();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu (Tài khoản có thể đã tồn tại): " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                this.txtUser.Enabled = true;
            }
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            this.txtUser.Enabled = true;
            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                int r = dgvNguoiDung.CurrentCell.RowIndex;
                string strUser = dgvNguoiDung.Rows[r].Cells[0].Value.ToString();

                cmd.CommandText = "Delete From thanhvien Where Username = '" + strUser + "'";
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteNonQuery();

                LoadData();
                MessageBox.Show("Đã xóa tài khoản thành công!");
            }
            catch (SqlException)
            {
                MessageBox.Show("Lỗi: Không thể xóa tài khoản này!");
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvNguoiDung_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
