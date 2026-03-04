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
    public partial class frmQuanLySanPham : Form
    {
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daSanPham = null;
        DataTable dtSanPham = null;
        bool Them;
        public frmQuanLySanPham()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                // Giả định bảng SanPham có 4 cột này. Hãy sửa lại nếu SQL của bạn khác.
                daSanPham = new SqlDataAdapter("SELECT MaSP, TenSP, DonVT, DonGia FROM SanPham", conn);
                dtSanPham = new DataTable();
                dtSanPham.Clear();
                daSanPham.Fill(dtSanPham);

                dgvSanPham.DataSource = dtSanPham;
                dgvSanPham.AutoResizeColumns();

                this.txtMaSP.ResetText();
                this.txtTenSP.ResetText();
                this.txtDonVT.ResetText();
                this.txtDonGia.ResetText();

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
                MessageBox.Show("Không lấy được dữ liệu sản phẩm!");
            }
        }
        private void frmQuanLySanPham_Load(object sender, EventArgs e)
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
            this.txtMaSP.ResetText();
            this.txtTenSP.ResetText();
            this.txtDonVT.ResetText();
            this.txtDonGia.ResetText();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaSP.Enabled = true;
            this.txtMaSP.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;
            this.panel1.Enabled = true;

            int r = dgvSanPham.CurrentCell.RowIndex;
            this.txtMaSP.Text = dgvSanPham.Rows[r].Cells[0].Value.ToString();
            this.txtTenSP.Text = dgvSanPham.Rows[r].Cells[1].Value.ToString();
            this.txtDonVT.Text = dgvSanPham.Rows[r].Cells[2].Value.ToString();
            this.txtDonGia.Text = dgvSanPham.Rows[r].Cells[3].Value.ToString();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaSP.Enabled = false; // Khóa Mã SP không cho sửa
            this.txtTenSP.Focus();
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
                    cmd.CommandText = "Insert Into SanPham (MaSP, TenSP, DonVT, DonGia) Values('" + txtMaSP.Text + "', N'" + txtTenSP.Text + "', N'" + txtDonVT.Text + "', " + txtDonGia.Text + ")";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm sản phẩm thành công!");
                }
                else
                {
                    int r = dgvSanPham.CurrentCell.RowIndex;
                    string strMaSP = dgvSanPham.Rows[r].Cells[0].Value.ToString();

                    cmd.CommandText = "Update SanPham Set TenSP = N'" + txtTenSP.Text + "', DonVT = N'" + txtDonVT.Text + "', DonGia = " + txtDonGia.Text + " Where MaSP = '" + strMaSP + "'";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã sửa thông tin thành công!");
                }

                LoadData();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu (Kiểm tra lại định dạng số ở Đơn giá): " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                this.txtMaSP.Enabled = true;
            }
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            this.txtMaSP.Enabled = true;
            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                int r = dgvSanPham.CurrentCell.RowIndex;
                string strMaSP = dgvSanPham.Rows[r].Cells[0].Value.ToString();

                cmd.CommandText = "Delete From SanPham Where MaSP = '" + strMaSP + "'";
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteNonQuery();

                LoadData();
                MessageBox.Show("Đã xóa sản phẩm!");
            }
            catch (SqlException)
            {
                MessageBox.Show("Không xóa được. Sản phẩm này có thể đã được bán trong Hóa Đơn!");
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
