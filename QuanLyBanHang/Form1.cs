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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Gọi form đăng nhập lên ngay khi Form1 vừa load
            dangnhap f_dangnhap = new dangnhap();
            f_dangnhap.ShowDialog();
            // Phóng to Form1 chạy full màn hình
            this.WindowState = FormWindowState.Maximized;
        }
        // Hàm dùng chung để mở form Xem danh mục
        public void XemDanhMuc(int intDanhmuc)
        {
            DMThanhPho tp = new DMThanhPho();
            tp.Text = intDanhmuc.ToString(); // Truyền con số định danh sang Form DMThanhPho
            tp.ShowDialog();
        }

        private void danhMụcThànhPhốToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(1);
        }

        private void danhMụcKháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(2);
        }

        private void danhMụcNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(3);
        }

        private void danhMụcSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(4);
        }

        private void quảnLýDanhMụcĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Danhmucthanhpho dmtp = new Danhmucthanhpho();
            dmtp.Text = "Quản Lý Danh Mục Thành Phố";
            dmtp.ShowDialog();
        }

        

        private void danhMụcChiTiếtHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(6);
        }

        private void đổiMậtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau f_doiMK = new frmDoiMatKhau();
            f_doiMK.ShowDialog();
        }

        private void quảnLýNgườiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyNguoi f_QLNguoi = new frmQuanLyNguoi();
            f_QLNguoi.ShowDialog();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dangnhap f = new dangnhap();
            f.ShowDialog();
        }

        private void cấuHìnhHệToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCauHinh f_CauHinh = new frmCauHinh();
            f_CauHinh.ShowDialog();
        }

        private void danhMụcHóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(5);
        }

        private void danhMụcKháchHàngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmQuanLyKhachHang f_QLKH = new frmQuanLyKhachHang();
            f_QLKH.ShowDialog();
        }

        private void danhMụcNhânViênToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmQuanLyNhanVien f_QLNV = new frmQuanLyNhanVien();
            f_QLNV.ShowDialog();
        }

        private void hệThốngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void danhMụcSảnPhẩmToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmQuanLySanPham f_QLSP = new frmQuanLySanPham();
            f_QLSP.ShowDialog();
        }

        private void danhMụcHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyHoaDon f_QLHD = new frmQuanLyHoaDon();
            f_QLHD.ShowDialog();
        }

        private void danhMụcChiTiếtHóaĐơnToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmQuanLyChiTietHoaDon f_QLCTHD = new frmQuanLyChiTietHoaDon();
            f_QLCTHD.ShowDialog();
        }

        private void hóaĐơnTheoKháchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHoaDonTheoKhachHang f_HD_KH = new frmHoaDonTheoKhachHang();
            f_HD_KH.ShowDialog();
        }

        private void hóaĐơnTheoSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHoaDonTheoSanPham f_HD_SP = new frmHoaDonTheoSanPham();
            f_HD_SP.ShowDialog();
        }

        private void hóaĐơnTheoNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHoaDonTheoNhanVien f_HD_NV = new frmHoaDonTheoNhanVien();
            f_HD_NV.ShowDialog();
        }

        private void chiTiếtHóaĐơnTheoNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChiTietHoaDonTheoNhanVien f_CTHD_NV = new frmChiTietHoaDonTheoNhanVien();
            f_CTHD_NV.ShowDialog();
        }

        private void kháchHàngTheoThànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKhachHangTheoThanhPho f_KH_TP = new frmKhachHangTheoThanhPho();
            f_KH_TP.ShowDialog();
        }

        private void hướngDẫnSửDụngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string huongDan = "PHẦN MỀM QUẢN LÝ BÁN HÀNG\n\n" +
                      "- Sử dụng menu 'Quản lý Danh mục đơn' để Thêm/Sửa/Xóa dữ liệu nền tảng.\n" +
                      "- Sử dụng menu 'Quản lý Danh mục theo nhóm' để tra cứu Hóa đơn và Chi tiết kết hợp.\n\n" +
                      "Chúc bạn có trải nghiệm tốt với hệ thống!";

            MessageBox.Show(huongDan, "Hướng dẫn sử dụng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tácGiảToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string thongTin = "BÀI TẬP LỚN: LẬP TRÌNH WINDOW FORM NÂNG CAO\n" +
                      "Đề tài: Quản Lý Bán Hàng\n\n" +
                      "NHÓM SINH VIÊN THỰC HIỆN:\n" +
                      "1. Nguyễn Huy Hoàng - 2200176\n" +
                      "2. Nguyễn Trung Đức - 2200286\n" +
                      "3. Đào Xuân Kiên - 2200208\n" +
                      "4. Vũ Minh Đức - 2201005\n\n" +
                      "Đơn vị: Đại học Công nghiệp Việt Hưng";

            MessageBox.Show(thongTin, "Thông tin Tác Giả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
