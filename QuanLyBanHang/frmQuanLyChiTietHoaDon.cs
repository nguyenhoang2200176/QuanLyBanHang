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
    public partial class frmQuanLyChiTietHoaDon : Form
    {
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daChiTiet = null;
        DataTable dtChiTiet = null;
        bool Them;
        public frmQuanLyChiTietHoaDon()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                daChiTiet = new SqlDataAdapter("SELECT MaHD, MaSP, SoLuong FROM ChiTietHoaDon", conn);
                dtChiTiet = new DataTable();
                dtChiTiet.Clear();
                daChiTiet.Fill(dtChiTiet);

                dgvChiTietHoaDon.DataSource = dtChiTiet;
                dgvChiTietHoaDon.AutoResizeColumns();

                this.txtMaHD.ResetText();
                this.txtMaSP.ResetText();
                this.txtSoLuong.ResetText();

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
                MessageBox.Show("Không lấy được dữ liệu chi tiết hóa đơn!");
            }
        }

        private void frmQuanLyChiTietHoaDon_Load(object sender, EventArgs e)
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
            this.txtMaHD.ResetText();
            this.txtMaSP.ResetText();
            this.txtSoLuong.ResetText();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaHD.Enabled = true;
            this.txtMaSP.Enabled = true;
            this.txtMaHD.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;
            this.panel1.Enabled = true;

            int r = dgvChiTietHoaDon.CurrentCell.RowIndex;
            this.txtMaHD.Text = dgvChiTietHoaDon.Rows[r].Cells[0].Value.ToString();
            this.txtMaSP.Text = dgvChiTietHoaDon.Rows[r].Cells[1].Value.ToString();
            this.txtSoLuong.Text = dgvChiTietHoaDon.Rows[r].Cells[2].Value.ToString();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            // Khóa cả Mã HD và Mã SP vì nó là khóa chính tổ hợp
            this.txtMaHD.Enabled = false;
            this.txtMaSP.Enabled = false;
            this.txtSoLuong.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string soLuong = string.IsNullOrWhiteSpace(txtSoLuong.Text) ? "0" : txtSoLuong.Text;

                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                if (Them)
                {
                    cmd.CommandText = "Insert Into ChiTietHoaDon (MaHD, MaSP, SoLuong) Values('" + txtMaHD.Text + "', '" + txtMaSP.Text + "', " + soLuong + ")";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm chi tiết hóa đơn!");
                }
                else
                {
                    int r = dgvChiTietHoaDon.CurrentCell.RowIndex;
                    string strMaHD = dgvChiTietHoaDon.Rows[r].Cells[0].Value.ToString();
                    string strMaSP = dgvChiTietHoaDon.Rows[r].Cells[1].Value.ToString();

                    cmd.CommandText = "Update ChiTietHoaDon Set SoLuong = " + soLuong + " Where MaHD = '" + strMaHD + "' AND MaSP = '" + strMaSP + "'";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã sửa số lượng thành công!");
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
                this.txtMaHD.Enabled = true;
                this.txtMaSP.Enabled = true;
            }
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            this.txtMaHD.Enabled = true;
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

                int r = dgvChiTietHoaDon.CurrentCell.RowIndex;
                string strMaHD = dgvChiTietHoaDon.Rows[r].Cells[0].Value.ToString();
                string strMaSP = dgvChiTietHoaDon.Rows[r].Cells[1].Value.ToString();

                cmd.CommandText = "Delete From ChiTietHoaDon Where MaHD = '" + strMaHD + "' AND MaSP = '" + strMaSP + "'";
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteNonQuery();

                LoadData();
                MessageBox.Show("Đã xóa chi tiết hóa đơn!");
            }
            catch (SqlException)
            {
                MessageBox.Show("Lỗi: Không thể xóa dữ liệu này!");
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
