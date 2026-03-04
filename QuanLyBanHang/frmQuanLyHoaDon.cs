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
    public partial class frmQuanLyHoaDon : Form
    {
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daHoaDon = null;
        DataTable dtHoaDon = null;
        bool Them;
        public frmQuanLyHoaDon()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                daHoaDon = new SqlDataAdapter("SELECT MaHD, MaKH, MaNV, NgayLapHD FROM HoaDon", conn);
                dtHoaDon = new DataTable();
                dtHoaDon.Clear();
                daHoaDon.Fill(dtHoaDon);

                dgvHoaDon.DataSource = dtHoaDon;
                dgvHoaDon.AutoResizeColumns();

                this.txtMaHD.ResetText();
                this.txtMaKH.ResetText();
                this.txtMaNV.ResetText();
                this.txtNgayLap.ResetText();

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
                MessageBox.Show("Có lỗi khi kết nối vào dữ liệu hóa đơn!");
            }
        }
        private void frmQuanLyHoaDon_Load(object sender, EventArgs e)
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
            this.txtMaKH.ResetText();
            this.txtMaNV.ResetText();
            this.txtNgayLap.ResetText();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaHD.Enabled = true;
            this.txtMaHD.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false;
            this.panel1.Enabled = true;

            int r = dgvHoaDon.CurrentCell.RowIndex;
            this.txtMaHD.Text = dgvHoaDon.Rows[r].Cells[0].Value.ToString();
            this.txtMaKH.Text = dgvHoaDon.Rows[r].Cells[1].Value.ToString();
            this.txtMaNV.Text = dgvHoaDon.Rows[r].Cells[2].Value.ToString();
            this.txtNgayLap.Text = dgvHoaDon.Rows[r].Cells[3].Value.ToString();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtMaHD.Enabled = false; // Mã HD khóa cứng không cho phép sửa đổi
            this.txtMaKH.Focus();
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
                    cmd.CommandText = "Insert Into HoaDon (MaHD, MaKH, MaNV, NgayLapHD) Values('" + txtMaHD.Text + "', '" + txtMaKH.Text + "', '" + txtMaNV.Text + "', '" + txtNgayLap.Text + "')";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Hóa đơn mới đã được lập thành công!");
                }
                else
                {
                    int r = dgvHoaDon.CurrentCell.RowIndex;
                    string strMaHD = dgvHoaDon.Rows[r].Cells[0].Value.ToString();

                    cmd.CommandText = "Update HoaDon Set MaKH = '" + txtMaKH.Text + "', MaNV = '" + txtMaNV.Text + "', NgayLapHD = '" + txtNgayLap.Text + "' Where MaHD = '" + strMaHD + "'";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật lại hóa đơn thành công!");
                }

                LoadData();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi lưu thông tin (Chú ý nhập đúng định dạng ngày tháng): " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                this.txtMaHD.Enabled = true;
            }
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            this.txtMaHD.Enabled = true;
            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                int r = dgvHoaDon.CurrentCell.RowIndex;
                string strMaHD = dgvHoaDon.Rows[r].Cells[0].Value.ToString();

                cmd.CommandText = "Delete From HoaDon Where MaHD = '" + strMaHD + "'";
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteNonQuery();

                LoadData();
                MessageBox.Show("Thao tác xóa hóa đơn thành công!");
            }
            catch (SqlException)
            {
                MessageBox.Show("Chưa thể xóa. Hóa đơn này còn đang vướng dữ liệu chi tiết!");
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
