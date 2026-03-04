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
    public partial class frmQuanLyKhachHang : Form
    {
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daKhachHang = null;
        DataTable dtKhachHang = null;
        bool Them;
        public frmQuanLyKhachHang()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                daKhachHang = new SqlDataAdapter("SELECT * FROM KhachHang", conn);
                dtKhachHang = new DataTable();
                dtKhachHang.Clear();
                daKhachHang.Fill(dtKhachHang);

                dgvKhachHang.DataSource = dtKhachHang;
                dgvKhachHang.AutoResizeColumns();

                // Xóa trống các ô Textbox
                this.txtMaKH.ResetText();
                this.txtTenCty.ResetText();
                this.txtDiaChi.ResetText();
                this.txtThanhPho.ResetText();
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
                MessageBox.Show("Không lấy được dữ liệu khách hàng!");
            }
        }
        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Them = true;
            this.txtMaKH.ResetText();
            this.txtTenCty.ResetText();
            this.txtDiaChi.ResetText();
            this.txtThanhPho.ResetText();
            this.txtDienThoai.ResetText();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaKH.Enabled = true;
            this.txtMaKH.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;
            this.panel1.Enabled = true;

            int r = dgvKhachHang.CurrentCell.RowIndex;
            this.txtMaKH.Text = dgvKhachHang.Rows[r].Cells[0].Value.ToString();
            this.txtTenCty.Text = dgvKhachHang.Rows[r].Cells[1].Value.ToString();
            this.txtDiaChi.Text = dgvKhachHang.Rows[r].Cells[2].Value.ToString();
            this.txtThanhPho.Text = dgvKhachHang.Rows[r].Cells[3].Value.ToString();
            this.txtDienThoai.Text = dgvKhachHang.Rows[r].Cells[4].Value.ToString();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaKH.Enabled = false; // Khóa Mã KH
            this.txtTenCty.Focus();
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
                    cmd.CommandText = "Insert Into KhachHang Values('" + txtMaKH.Text + "', N'" + txtTenCty.Text + "', N'" + txtDiaChi.Text + "', '" + txtThanhPho.Text + "', '" + txtDienThoai.Text + "')";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm mới thành công!");
                }
                else
                {
                    int r = dgvKhachHang.CurrentCell.RowIndex;
                    string strMaKH = dgvKhachHang.Rows[r].Cells[0].Value.ToString();

                    cmd.CommandText = "Update KhachHang Set TenCty = N'" + txtTenCty.Text + "', DiaChi = N'" + txtDiaChi.Text + "', ThanhPho = '" + txtThanhPho.Text + "', DienThoai = '" + txtDienThoai.Text + "' Where MaKH = '" + strMaKH + "'";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã sửa thành công!");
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
                this.txtMaKH.Enabled = true;
            }
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            this.txtMaKH.Enabled = true;
            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                int r = dgvKhachHang.CurrentCell.RowIndex;
                string strMaKH = dgvKhachHang.Rows[r].Cells[0].Value.ToString();

                cmd.CommandText = "Delete From KhachHang Where MaKH = '" + strMaKH + "'";
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteNonQuery();

                LoadData();
                MessageBox.Show("Đã xóa khách hàng!");
            }
            catch (SqlException)
            {
                MessageBox.Show("Không xóa được. Có thể khách hàng này đang có Hóa đơn!");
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

        private void frmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
