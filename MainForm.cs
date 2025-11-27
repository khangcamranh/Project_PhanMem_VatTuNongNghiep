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

namespace PhanMem_CuaHangVatTuNongNghiep
{
    public partial class MainForm : Form
    {
        // Khai báo kết nối và bảng giỏ hàng
        SqlConnection conn;
        DataTable dtGioHang;

        public MainForm()
        {
            InitializeComponent();
            conn = new SqlConnection(@"Data Source=DESKTOP-RRNPJ89;Initial Catalog=QL_CuaHangQuanLyVatTuNongNghiep;Integrated Security=True");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 1. Khởi tạo giỏ hàng
            KhoiTaoGioHang();

            // 2. Tắt sự kiện ComboBox tạm thời để tránh nó tự lọc khi đang load dữ liệu
            cboDanhMuc.SelectedIndexChanged -= cboDanhMuc_SelectedIndexChanged;

            // 3. Load dữ liệu vào ComboBox
            Load_NhanVien();
            Load_DanhMuc();
            cboDanhMuc.SelectedIndex = -1;
            cboDanhMuc.Text = "--- Tất cả sản phẩm ---";

            // 4. Bật lại sự kiện
            cboDanhMuc.SelectedIndexChanged += cboDanhMuc_SelectedIndexChanged;

            // 5.Gọi hàm load tất cả thay vì load theo danh mục
            Load_TatCaSanPham();
        }

        // =========================================================================
        // PHẦN 1: XỬ LÝ LOAD DỮ LIỆU
        // =========================================================================

        public void Load_TatCaSanPham()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string sql = @"SELECT MaSP, TenSP, DonVi, DonGia, SoLuongTon 
                       FROM SanPham";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                daGVSanPham.DataSource = dt;
                CauHinhGiaoDienSP(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load tất cả sản phẩm: " + ex.Message);
            }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        public void Load_DanhMuc()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "SELECT MaLoai, TenLoai FROM LoaiSanPham";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                // Tạo một dòng mới đại diện cho "Tất cả"
                DataRow row = dt.NewRow();
                row["MaLoai"] = "ALL"; 
                row["TenLoai"] = "--- Tất cả sản phẩm ---";
                // Chèn vào vị trí đầu tiên (index 0)
                dt.Rows.InsertAt(row, 0);
                cboDanhMuc.DisplayMember = "TenLoai";
                cboDanhMuc.ValueMember = "MaLoai";
                cboDanhMuc.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load danh mục: " + ex.Message);
            }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        public void Load_NhanVien()
        {
            try
            {
                if (conn.State == ConnectionState.Closed ) conn.Open();
                string sql = "SELECT MaNV, TenNV FROM NhanVien";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                // Xử lý dữ liệu nhân viên ở đây (nếu cần)
                cbNhanVien.DataSource = dt;
                cbNhanVien.DisplayMember = "TenNV";
                cbNhanVien.ValueMember = "MaNV";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load danh mục nhân viên: " + ex.Message);
                throw;
            }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        public void Load_SanPhamTheoDanhMuc(string maLoai)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string sql = @"SELECT MaSP, TenSP, DonVi, DonGia, SoLuongTon 
                               FROM SanPham 
                               WHERE MaLoai = @maloai";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maloai", maLoai);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                daGVSanPham.DataSource = dt;
                CauHinhGiaoDienSP(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load sản phẩm: " + ex.Message);
            }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        public void TimKiemSanPham(string tuKhoa)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand("sp_TimKiemSanPham", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                daGVSanPham.DataSource = dt;
                CauHinhGiaoDienSP();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
            finally { if (conn.State == ConnectionState.Open) conn.Close(); }
        }

        // Hàm phụ để đặt tên cột tiếng Việt cho GridView Sản Phẩm
        private void CauHinhGiaoDienSP()
        {
            if (daGVSanPham.Columns.Contains("MaSP"))
            {
                daGVSanPham.Columns["MaSP"].Visible = false; 
                daGVSanPham.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
                daGVSanPham.Columns["DonVi"].HeaderText = "Đơn Vị";
                daGVSanPham.Columns["DonGia"].HeaderText = "Đơn Giá";
                daGVSanPham.Columns["SoLuongTon"].HeaderText = "Tồn Kho";

                daGVSanPham.Columns["DonGia"].DefaultCellStyle.Format = "#,###";

                daGVSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        // =========================================================================
        // PHẦN 2: XỬ LÝ GIỎ HÀNG (MUA HÀNG)
        // =========================================================================

        private void KhoiTaoGioHang()
        {
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaSP");
            dtGioHang.Columns.Add("TenSP");
            dtGioHang.Columns.Add("SoLuong", typeof(int));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal));

            daGV_chitietHoadon.DataSource = dtGioHang;

            // Định dạng hiển thị
            daGV_chitietHoadon.Columns["DonGia"].DefaultCellStyle.Format = "#,###";
            daGV_chitietHoadon.Columns["ThanhTien"].DefaultCellStyle.Format = "#,###";
            daGV_chitietHoadon.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
            daGV_chitietHoadon.Columns["SoLuong"].HeaderText = "SL";
            daGV_chitietHoadon.Columns["DonGia"].HeaderText = "Đơn Giá";
            daGV_chitietHoadon.Columns["ThanhTien"].HeaderText = "Thành Tiền";
            daGV_chitietHoadon.Columns["MaSP"].Visible = false;
            daGV_chitietHoadon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btn_ThemvaoHoadon_Click(object sender, EventArgs e)
        {
            // Kiểm tra chọn
            if (daGVSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần bán!", "Thông báo");
                return;
            }

            // Kiểm tra số lượng
            int soLuongMua = (int)numericUpDown1.Value;
            if (soLuongMua <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0", "Thông báo");
                return;
            }

            // Lấy thông tin từ dòng đang chọn
            string maSP = daGVSanPham.CurrentRow.Cells["MaSP"].Value.ToString();
            string tenSP = daGVSanPham.CurrentRow.Cells["TenSP"].Value.ToString();

            // Xử lý an toàn cho Đơn giá (phòng trường hợp null hoặc lỗi format)
            decimal donGia = 0;
            if (daGVSanPham.CurrentRow.Cells["DonGia"].Value != DBNull.Value)
            {
                donGia = Convert.ToDecimal(daGVSanPham.CurrentRow.Cells["DonGia"].Value);
            }

            // Kiểm tra tồn kho
            int tonKho = Convert.ToInt32(daGVSanPham.CurrentRow.Cells["SoLuongTon"].Value);
            if (soLuongMua > tonKho)
            {
                MessageBox.Show("Kho chỉ còn " + tonKho + " sản phẩm!", "Cảnh báo");
                return;
            }

            // Logic thêm/cộng dồn vào giỏ
            bool daCoTrongGio = false;
            foreach (DataRow row in dtGioHang.Rows)
            {
                if (row["MaSP"].ToString() == maSP)
                {
                    int soLuongCu = (int)row["SoLuong"];
                    // Kiểm tra xem cộng dồn vào có vượt quá tồn kho không
                    if (soLuongCu + soLuongMua > tonKho)
                    {
                        MessageBox.Show("Tổng số lượng trong giỏ đã vượt quá tồn kho!", "Cảnh báo");
                        return;
                    }

                    row["SoLuong"] = soLuongCu + soLuongMua;
                    row["ThanhTien"] = (soLuongCu + soLuongMua) * donGia;
                    daCoTrongGio = true;
                    break;
                }
            }

            if (!daCoTrongGio)
            {
                dtGioHang.Rows.Add(maSP, tenSP, soLuongMua, donGia, soLuongMua * donGia);
            }

            CapNhatTongTien();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (daGV_chitietHoadon.CurrentRow != null)
            {
                int index = daGV_chitietHoadon.CurrentRow.Index;
                dtGioHang.Rows.RemoveAt(index);
                CapNhatTongTien();
            }
            else
            {
                MessageBox.Show("Chọn sản phẩm bên giỏ hàng để xóa!", "Thông báo");
            }
        }

        private void CapNhatTongTien()
        {
            decimal tongTien = 0;
            foreach (DataRow row in dtGioHang.Rows)
            {
                tongTien += Convert.ToDecimal(row["ThanhTien"]);
            }
            lblTongTien.Text = tongTien.ToString("#,###") + " VND";

            
        }

        // =========================================================================
        // PHẦN 3: CÁC SỰ KIỆN KHÁC
        // =========================================================================

        private void cboDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDanhMuc.SelectedValue != null)
            {
                try
                {
                    string maLoai = cboDanhMuc.SelectedValue.ToString();

                    // Nếu chọn mục "Tất cả"
                    if (maLoai == "ALL")
                    {
                        Load_TatCaSanPham();
                    }
                    else
                    {
                        Load_SanPhamTheoDanhMuc(maLoai);
                    }
                }
                catch { }
            }
        }

        private void btn_Timsanpham_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimsanPham.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                // Nếu rỗng thì load lại theo danh mục đang chọn
                if (cboDanhMuc.SelectedValue != null)
                    Load_SanPhamTheoDanhMuc(cboDanhMuc.SelectedValue.ToString());
            }
            else
            {
                TimKiemSanPham(tuKhoa);
            }
        }

        private void DanhMuc_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            
        }
    }
}