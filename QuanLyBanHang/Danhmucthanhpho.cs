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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace QuanLyBanHang
{
    public partial class Danhmucthanhpho : Form
    {
        // Chuỗi kết nối của máy bạn
        string ketnoi = @"Data Source=DESKTOP-M4HOITL; Initial Catalog=quanlybanhang1; Integrated Security=True;";
        SqlConnection conn = null;
        SqlDataAdapter daThanhPho = null;
        DataTable dtThanhPho = null;

        // Biến cờ để đánh dấu đang Thêm hay Sửa
        bool Them;
        public Danhmucthanhpho()
        {
            InitializeComponent();
        }

        // Hàm dùng chung để tải dữ liệu và thiết lập trạng thái các nút
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(ketnoi);
                daThanhPho = new SqlDataAdapter("SELECT * FROM THANHPHO", conn);
                dtThanhPho = new DataTable();
                dtThanhPho.Clear();
                daThanhPho.Fill(dtThanhPho);

                dgvThanhpho.DataSource = dtThanhPho;
                dgvThanhpho.AutoResizeColumns();

                // Xóa trống các ô nhập liệu
                this.txtThanhpho.ResetText();
                this.txtTenthanhpho.ResetText();

                // Khóa nút Lưu, Hủy và khung nhập liệu (panel1)
                this.btnLuu.Enabled = false;
                this.btnHuybo.Enabled = false;
                this.panel1.Enabled = false;

                // Mở các nút Thêm, Sửa, Xóa, Thoát
                this.btnThem.Enabled = true;
                this.btnSua.Enabled = true;
                this.btnXoa.Enabled = true;
                this.btnThoat.Enabled = true;
            }
            catch (SqlException)
            {
                MessageBox.Show("Không lấy được nội dung trong table THANHPHO. Lỗi rồi!!!");
            }
        }

        private void Danhmucthanhpho_Load(object sender, EventArgs e)
        {
            LoadData(); // Gọi hàm tải dữ liệu khi mở form
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Them = true; // Bật cờ Thêm

            this.txtThanhpho.ResetText();
            this.txtTenthanhpho.ResetText();

            // Cho phép nhập liệu và hiện nút Lưu, Hủy
            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;
            this.panel1.Enabled = true;

            // Khóa các nút không liên quan
            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            this.txtThanhpho.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Them = false; // Tắt cờ Thêm (nghĩa là đang Sửa)
            this.panel1.Enabled = true;

            // Đẩy dữ liệu từ dòng đang chọn trên DataGridView lên các ô Textbox
            int r = dgvThanhpho.CurrentCell.RowIndex;
            this.txtThanhpho.Text = dgvThanhpho.Rows[r].Cells[0].Value.ToString();
            this.txtTenthanhpho.Text = dgvThanhpho.Rows[r].Cells[1].Value.ToString();

            this.btnLuu.Enabled = true;
            this.btnHuybo.Enabled = true;

            this.btnThem.Enabled = false;
            this.btnSua.Enabled = false;
            this.btnXoa.Enabled = false;
            this.btnThoat.Enabled = false;

            // Khóa ô Mã Thành Phố vì không được sửa Khóa chính
            this.txtThanhpho.Enabled = false;
            this.txtTenthanhpho.Focus();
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
                    // Câu lệnh Thêm (Có chữ N để hỗ trợ tiếng Việt có dấu)
                    cmd.CommandText = "Insert Into ThanhPho Values('" + txtThanhpho.Text + "', N'" + txtTenthanhpho.Text + "')";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm xong!");
                }
                else
                {
                    // Câu lệnh Sửa
                    int r = dgvThanhpho.CurrentCell.RowIndex;
                    string strTHANHPHO = dgvThanhpho.Rows[r].Cells[0].Value.ToString();
                    cmd.CommandText = "Update ThanhPho Set TenThanhPho = N'" + txtTenthanhpho.Text + "' Where ThanhPho = '" + strTHANHPHO + "'";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã sửa xong!");
                }

                LoadData();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không lưu được. Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
                this.txtThanhpho.Enabled = true;
            }
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            this.txtThanhpho.Enabled = true; // Mở lại ô Mã TP lỡ có bị khóa ở hàm Sửa
            LoadData(); // Gọi lại LoadData để reset mọi thứ về ban đầu
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                int r = dgvThanhpho.CurrentCell.RowIndex;
                string strTHANHPHO = dgvThanhpho.Rows[r].Cells[0].Value.ToString();

                // Câu lệnh Xóa
                cmd.CommandText = "Delete From ThanhPho Where ThanhPho = '" + strTHANHPHO + "'";
                cmd.ExecuteNonQuery();

                LoadData();
                MessageBox.Show("Đã xóa xong!");
            }
            catch (SqlException)
            {
                MessageBox.Show("Không xóa được. Thành phố này có thể đang được dùng ở bảng Khách Hàng!");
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
