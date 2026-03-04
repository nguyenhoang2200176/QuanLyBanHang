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
    public partial class frmQuanLyNhanVien : Form
    {
        // Chuỗi kết nối đúng với SQL Server của bạn
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daNhanVien = null;
        DataTable dtNhanVien = null;
        bool Them;
        public frmQuanLyNhanVien()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                // Truy vấn bảng Nhân Viên
                daNhanVien = new SqlDataAdapter("SELECT MaNV, Ho, Ten, DiaChi, DienThoai FROM NhanVien", conn);
                dtNhanVien = new DataTable();
                dtNhanVien.Clear();
                daNhanVien.Fill(dtNhanVien);

                dgvNhanVien.DataSource = dtNhanVien;
                dgvNhanVien.AutoResizeColumns();

                // Xóa trống các ô TextBox
                this.txtMaNV.ResetText();
                this.txtHo.ResetText();
                this.txtTen.ResetText();
                this.txtDiaChi.ResetText();
                this.txtDienThoai.ResetText();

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
                MessageBox.Show("Không lấy được dữ liệu nhân viên!");
            }
        }
        private void frmQuanLyNhanVien_Load(object sender, EventArgs e)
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
            this.txtMaNV.ResetText();
            this.txtHo.ResetText();
            this.txtTen.ResetText();
            this.txtDiaChi.ResetText();
            this.txtDienThoai.ResetText();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaNV.Enabled = true; // Cho phép nhập Mã NV khi Thêm
            this.txtMaNV.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;
            this.panel1.Enabled = true;

            int r = dgvNhanVien.CurrentCell.RowIndex;
            // Đổ dữ liệu từ DataGridView lên TextBox
            this.txtMaNV.Text = dgvNhanVien.Rows[r].Cells[0].Value.ToString();
            this.txtHo.Text = dgvNhanVien.Rows[r].Cells[1].Value.ToString();
            this.txtTen.Text = dgvNhanVien.Rows[r].Cells[2].Value.ToString();
            this.txtDiaChi.Text = dgvNhanVien.Rows[r].Cells[3].Value.ToString();
            this.txtDienThoai.Text = dgvNhanVien.Rows[r].Cells[4].Value.ToString();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaNV.Enabled = false; // Khóa Mã NV (Khóa chính không được sửa)
            this.txtHo.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                if (Them)
                {
                    // Cú pháp Insert (dùng N'' cho tiếng Việt có dấu)
                    cmd.CommandText = "Insert Into NhanVien (MaNV, Ho, Ten, DiaChi, DienThoai) Values('" + txtMaNV.Text + "', N'" + txtHo.Text + "', N'" + txtTen.Text + "', N'" + txtDiaChi.Text + "', '" + txtDienThoai.Text + "')";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm nhân viên thành công!");
                }
                else
                {
                    int r = dgvNhanVien.CurrentCell.RowIndex;
                    string strMaNV = dgvNhanVien.Rows[r].Cells[0].Value.ToString();

                    // Cú pháp Update
                    cmd.CommandText = "Update NhanVien Set Ho = N'" + txtHo.Text + "', Ten = N'" + txtTen.Text + "', DiaChi = N'" + txtDiaChi.Text + "', DienThoai = '" + txtDienThoai.Text + "' Where MaNV = '" + strMaNV + "'";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã sửa thông tin nhân viên thành công!");
                }

                LoadData();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                this.txtMaNV.Enabled = true;
            }
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            this.txtMaNV.Enabled = true;
            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                int r = dgvNhanVien.CurrentCell.RowIndex;
                string strMaNV = dgvNhanVien.Rows[r].Cells[0].Value.ToString();

                // Cú pháp xóa
                cmd.CommandText = "Delete From NhanVien Where MaNV = '" + strMaNV + "'";
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteNonQuery();

                LoadData();
                MessageBox.Show("Đã xóa nhân viên thành công!");
            }
            catch (SqlException)
            {
                MessageBox.Show("Không xóa được. Nhân viên này có thể đang liên kết với Hóa Đơn!");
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
    }
}
