using System.Windows.Forms;
using System.Drawing;

namespace PhanMem_CuaHangVatTuNongNghiep
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýKháchHàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thốngKêToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.daGV_chitietHoadon = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnXoaSP = new System.Windows.Forms.Button();
            this.btnThanhtoan = new System.Windows.Forms.Button();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboDanhMuc = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_Timsanpham = new System.Windows.Forms.Button();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.btn_ThemvaoHoadon = new System.Windows.Forms.Button();
            this.txtTimsanPham = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.daGVSanPham = new System.Windows.Forms.DataGridView();
            this.cbNhanVien = new System.Windows.Forms.ComboBox();
            this.btnInhoadon = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.daGV_chitietHoadon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.daGVSanPham)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hệThốngToolStripMenuItem,
            this.DanhMuc,
            this.quảnLýKháchHàngToolStripMenuItem,
            this.thốngKêToolStripMenuItem,
            this.đăngXuấtToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1954, 48);
            this.menuStrip1.TabIndex = 15;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(135, 40);
            this.hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // DanhMuc
            // 
            this.DanhMuc.Name = "DanhMuc";
            this.DanhMuc.Size = new System.Drawing.Size(257, 40);
            this.DanhMuc.Text = "Danh mục nhân viên";
            this.DanhMuc.Click += new System.EventHandler(this.DanhMuc_Click);
            // 
            // quảnLýKháchHàngToolStripMenuItem
            // 
            this.quảnLýKháchHàngToolStripMenuItem.Name = "quảnLýKháchHàngToolStripMenuItem";
            this.quảnLýKháchHàngToolStripMenuItem.Size = new System.Drawing.Size(248, 40);
            this.quảnLýKháchHàngToolStripMenuItem.Text = "Quản lý khách hàng";
            // 
            // thốngKêToolStripMenuItem
            // 
            this.thốngKêToolStripMenuItem.Name = "thốngKêToolStripMenuItem";
            this.thốngKêToolStripMenuItem.Size = new System.Drawing.Size(135, 40);
            this.thốngKêToolStripMenuItem.Text = "Thống kê";
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(143, 40);
            this.đăngXuấtToolStripMenuItem.Text = "Đăng xuất";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbNhanVien);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(3, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(625, 114);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin hóa đơn";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(256, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nhân viên bán hàng";
            // 
            // daGV_chitietHoadon
            // 
            this.daGV_chitietHoadon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.daGV_chitietHoadon.Location = new System.Drawing.Point(3, 195);
            this.daGV_chitietHoadon.Name = "daGV_chitietHoadon";
            this.daGV_chitietHoadon.RowHeadersWidth = 82;
            this.daGV_chitietHoadon.RowTemplate.Height = 33;
            this.daGV_chitietHoadon.Size = new System.Drawing.Size(801, 601);
            this.daGV_chitietHoadon.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PhanMem_CuaHangVatTuNongNghiep.Properties.Resources._plants__nature;
            this.pictureBox1.Location = new System.Drawing.Point(635, 17);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(169, 162);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel3.Controls.Add(this.btnXoaSP);
            this.panel3.Controls.Add(this.btnThanhtoan);
            this.panel3.Controls.Add(this.btnInhoadon);
            this.panel3.Controls.Add(this.lblTongTien);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.pictureBox1);
            this.panel3.Controls.Add(this.daGV_chitietHoadon);
            this.panel3.Controls.Add(this.groupBox1);
            this.panel3.Location = new System.Drawing.Point(1140, 66);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(814, 928);
            this.panel3.TabIndex = 14;
            // 
            // btnXoaSP
            // 
            this.btnXoaSP.Location = new System.Drawing.Point(3, 131);
            this.btnXoaSP.Name = "btnXoaSP";
            this.btnXoaSP.Size = new System.Drawing.Size(249, 48);
            this.btnXoaSP.TabIndex = 9;
            this.btnXoaSP.Text = "Xóa sản phẩm";
            this.btnXoaSP.UseVisualStyleBackColor = true;
            this.btnXoaSP.Click += new System.EventHandler(this.btnXoaSP_Click);
            // 
            // btnThanhtoan
            // 
            this.btnThanhtoan.Location = new System.Drawing.Point(3, 802);
            this.btnThanhtoan.Name = "btnThanhtoan";
            this.btnThanhtoan.Size = new System.Drawing.Size(190, 48);
            this.btnThanhtoan.TabIndex = 8;
            this.btnThanhtoan.Text = "Thanh toán";
            this.btnThanhtoan.UseVisualStyleBackColor = true;
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongTien.ForeColor = System.Drawing.Color.Red;
            this.lblTongTien.Location = new System.Drawing.Point(191, 875);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(134, 50);
            this.lblTongTien.TabIndex = 4;
            this.lblTongTien.Text = "0 VND";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(3, 875);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(199, 50);
            this.label6.TabIndex = 3;
            this.label6.Text = "Tổng tiền:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(182, 37);
            this.label3.TabIndex = 2;
            this.label3.Text = "Lọc danh mục";
            // 
            // cboDanhMuc
            // 
            this.cboDanhMuc.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cboDanhMuc.FormattingEnabled = true;
            this.cboDanhMuc.Location = new System.Drawing.Point(272, 24);
            this.cboDanhMuc.Name = "cboDanhMuc";
            this.cboDanhMuc.Size = new System.Drawing.Size(397, 45);
            this.cboDanhMuc.TabIndex = 3;
            this.cboDanhMuc.SelectedIndexChanged += new System.EventHandler(this.cboDanhMuc_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(247, 37);
            this.label4.TabIndex = 4;
            this.label4.Text = "Tìm kiếm sản phẩm";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.btn_Timsanpham);
            this.panel2.Controls.Add(this.numericUpDown1);
            this.panel2.Controls.Add(this.btn_ThemvaoHoadon);
            this.panel2.Controls.Add(this.txtTimsanPham);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.cboDanhMuc);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Location = new System.Drawing.Point(12, 66);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1119, 155);
            this.panel2.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(768, 93);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 40);
            this.label5.TabIndex = 9;
            this.label5.Text = "số lượng";
            // 
            // btn_Timsanpham
            // 
            this.btn_Timsanpham.Location = new System.Drawing.Point(690, 94);
            this.btn_Timsanpham.Name = "btn_Timsanpham";
            this.btn_Timsanpham.Size = new System.Drawing.Size(79, 46);
            this.btn_Timsanpham.TabIndex = 8;
            this.btn_Timsanpham.Text = "Tìm";
            this.btn_Timsanpham.UseVisualStyleBackColor = true;
            this.btn_Timsanpham.Click += new System.EventHandler(this.btn_Timsanpham_Click);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(902, 94);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(95, 43);
            this.numericUpDown1.TabIndex = 7;
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // btn_ThemvaoHoadon
            // 
            this.btn_ThemvaoHoadon.Location = new System.Drawing.Point(690, 21);
            this.btn_ThemvaoHoadon.Name = "btn_ThemvaoHoadon";
            this.btn_ThemvaoHoadon.Size = new System.Drawing.Size(307, 48);
            this.btn_ThemvaoHoadon.TabIndex = 6;
            this.btn_ThemvaoHoadon.Text = "Thêm vào hóa đơn";
            this.btn_ThemvaoHoadon.UseVisualStyleBackColor = true;
            this.btn_ThemvaoHoadon.Click += new System.EventHandler(this.btn_ThemvaoHoadon_Click);
            // 
            // txtTimsanPham
            // 
            this.txtTimsanPham.Location = new System.Drawing.Point(272, 96);
            this.txtTimsanPham.Name = "txtTimsanPham";
            this.txtTimsanPham.Size = new System.Drawing.Size(397, 43);
            this.txtTimsanPham.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.daGVSanPham);
            this.panel1.Location = new System.Drawing.Point(13, 227);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1121, 767);
            this.panel1.TabIndex = 0;
            // 
            // daGVSanPham
            // 
            this.daGVSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.daGVSanPham.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.daGVSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.daGVSanPham.Location = new System.Drawing.Point(3, 3);
            this.daGVSanPham.Name = "daGVSanPham";
            this.daGVSanPham.RowHeadersWidth = 82;
            this.daGVSanPham.RowTemplate.Height = 33;
            this.daGVSanPham.Size = new System.Drawing.Size(1115, 761);
            this.daGVSanPham.TabIndex = 2;
            // 
            // cbNhanVien
            // 
            this.cbNhanVien.FormattingEnabled = true;
            this.cbNhanVien.Location = new System.Drawing.Point(268, 52);
            this.cbNhanVien.Name = "cbNhanVien";
            this.cbNhanVien.Size = new System.Drawing.Size(351, 45);
            this.cbNhanVien.TabIndex = 1;
            // 
            // btnInhoadon
            // 
            this.btnInhoadon.Location = new System.Drawing.Point(200, 802);
            this.btnInhoadon.Name = "btnInhoadon";
            this.btnInhoadon.Size = new System.Drawing.Size(204, 48);
            this.btnInhoadon.TabIndex = 7;
            this.btnInhoadon.Text = "In hóa đơn";
            this.btnInhoadon.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Ivory;
            this.ClientSize = new System.Drawing.Size(1954, 1070);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vật Tư Nông Nghiệp";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.daGV_chitietHoadon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.daGVSanPham)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private MenuStrip menuStrip1;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem DanhMuc;
        private ToolStripMenuItem quảnLýKháchHàngToolStripMenuItem;
        private ToolStripMenuItem thốngKêToolStripMenuItem;
        private ToolStripMenuItem đăngXuấtToolStripMenuItem;
        private GroupBox groupBox1;
        private Label label1;
        private DataGridView daGV_chitietHoadon;
        private PictureBox pictureBox1;
        private Panel panel3;
        private Label label3;
        private ComboBox cboDanhMuc;
        private Label label4;
        private Panel panel2;
        private Panel panel1;
        private TextBox txtTimsanPham;
        private DataGridView daGVSanPham;
        private Button btn_ThemvaoHoadon;
        private NumericUpDown numericUpDown1;
        private Button btn_Timsanpham;
        private Label label5;
        private Label label6;
        private Button btnThanhtoan;
        private Label lblTongTien;
        private Button btnXoaSP;
        private ComboBox cbNhanVien;
        private Button btnInhoadon;
    }
}
