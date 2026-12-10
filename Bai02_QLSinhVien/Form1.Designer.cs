namespace Bai02_QLSinhVien
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtMSSV = new TextBox();
            ThongTinSV = new GroupBox();
            cbKhoa = new ComboBox();
            rdbNu = new RadioButton();
            rdbNam = new RadioButton();
            NgaySinh = new DateTimePicker();
            txtDTB = new TextBox();
            txtHoTen = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            bntThem = new Button();
            bntCapNhat = new Button();
            bntXoa = new Button();
            bntLamMoi = new Button();
            label8 = new Label();
            txtTimKiem = new TextBox();
            lvDSSV = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            lbTongSv = new Label();
            ThongTinSV.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 32);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 0;
            label1.Text = "MSSV:";
            // 
            // txtMSSV
            // 
            txtMSSV.Location = new Point(50, 29);
            txtMSSV.Name = "txtMSSV";
            txtMSSV.Size = new Size(144, 23);
            txtMSSV.TabIndex = 1;
            // 
            // ThongTinSV
            // 
            ThongTinSV.Controls.Add(cbKhoa);
            ThongTinSV.Controls.Add(rdbNu);
            ThongTinSV.Controls.Add(rdbNam);
            ThongTinSV.Controls.Add(NgaySinh);
            ThongTinSV.Controls.Add(txtDTB);
            ThongTinSV.Controls.Add(txtHoTen);
            ThongTinSV.Controls.Add(label7);
            ThongTinSV.Controls.Add(label6);
            ThongTinSV.Controls.Add(label5);
            ThongTinSV.Controls.Add(label4);
            ThongTinSV.Controls.Add(label3);
            ThongTinSV.Controls.Add(label2);
            ThongTinSV.Controls.Add(txtMSSV);
            ThongTinSV.Controls.Add(label1);
            ThongTinSV.Location = new Point(12, 12);
            ThongTinSV.Name = "ThongTinSV";
            ThongTinSV.Size = new Size(569, 192);
            ThongTinSV.TabIndex = 2;
            ThongTinSV.TabStop = false;
            ThongTinSV.Text = "Thông tin sinh viên";
            // 
            // cbKhoa
            // 
            cbKhoa.FormattingEnabled = true;
            cbKhoa.Items.AddRange(new object[] { "Công Nghệ Thông Tin", "Kinh Tế", "Y", "Dược", "Xây Dựng" });
            cbKhoa.Location = new Point(50, 131);
            cbKhoa.Name = "cbKhoa";
            cbKhoa.Size = new Size(181, 23);
            cbKhoa.TabIndex = 13;
            cbKhoa.SelectedIndexChanged += cbKhoa_SelectedIndexChanged;
            // 
            // rdbNu
            // 
            rdbNu.AutoSize = true;
            rdbNu.Location = new Point(331, 84);
            rdbNu.Name = "rdbNu";
            rdbNu.Size = new Size(41, 19);
            rdbNu.TabIndex = 12;
            rdbNu.TabStop = true;
            rdbNu.Text = "Nữ";
            rdbNu.TextAlign = ContentAlignment.MiddleCenter;
            rdbNu.UseVisualStyleBackColor = true;
            // 
            // rdbNam
            // 
            rdbNam.AutoSize = true;
            rdbNam.Location = new Point(274, 84);
            rdbNam.Name = "rdbNam";
            rdbNam.Size = new Size(51, 19);
            rdbNam.TabIndex = 11;
            rdbNam.TabStop = true;
            rdbNam.Text = "Nam";
            rdbNam.UseVisualStyleBackColor = true;
            // 
            // NgaySinh
            // 
            NgaySinh.Format = DateTimePickerFormat.Short;
            NgaySinh.Location = new Point(75, 80);
            NgaySinh.Name = "NgaySinh";
            NgaySinh.Size = new Size(119, 23);
            NgaySinh.TabIndex = 10;
            // 
            // txtDTB
            // 
            txtDTB.Location = new Point(457, 83);
            txtDTB.Name = "txtDTB";
            txtDTB.Size = new Size(100, 23);
            txtDTB.TabIndex = 9;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(288, 29);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(163, 23);
            txtHoTen.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(231, 89);
            label7.Name = "label7";
            label7.Size = new Size(0, 15);
            label7.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 131);
            label6.Name = "label6";
            label6.Size = new Size(37, 15);
            label6.TabIndex = 6;
            label6.Text = "Khoa:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(396, 84);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 5;
            label5.Text = "Điểm TB:";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(213, 84);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 4;
            label4.Text = "Giới tính:";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 84);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 3;
            label3.Text = "Ngày sinh:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(221, 32);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 2;
            label2.Text = "Họ và tên:";
            // 
            // bntThem
            // 
            bntThem.BackColor = Color.Lime;
            bntThem.Location = new Point(12, 229);
            bntThem.Name = "bntThem";
            bntThem.Size = new Size(93, 39);
            bntThem.TabIndex = 3;
            bntThem.Text = "Thêm";
            bntThem.UseVisualStyleBackColor = false;
            bntThem.Click += bntThem_Click;
            // 
            // bntCapNhat
            // 
            bntCapNhat.BackColor = Color.Blue;
            bntCapNhat.ForeColor = Color.FromArgb(255, 128, 128);
            bntCapNhat.Location = new Point(150, 229);
            bntCapNhat.Name = "bntCapNhat";
            bntCapNhat.Size = new Size(93, 39);
            bntCapNhat.TabIndex = 4;
            bntCapNhat.Text = "Cập nhật ";
            bntCapNhat.UseVisualStyleBackColor = false;
            bntCapNhat.Click += bntCapNhat_Click;
            // 
            // bntXoa
            // 
            bntXoa.BackColor = Color.Red;
            bntXoa.Location = new Point(286, 229);
            bntXoa.Name = "bntXoa";
            bntXoa.Size = new Size(93, 39);
            bntXoa.TabIndex = 5;
            bntXoa.Text = "Xóa";
            bntXoa.UseVisualStyleBackColor = false;
            bntXoa.Click += bntXoa_Click;
            // 
            // bntLamMoi
            // 
            bntLamMoi.BackColor = Color.Gray;
            bntLamMoi.Location = new Point(418, 229);
            bntLamMoi.Name = "bntLamMoi";
            bntLamMoi.Size = new Size(93, 39);
            bntLamMoi.TabIndex = 6;
            bntLamMoi.Text = "Làm mới";
            bntLamMoi.UseVisualStyleBackColor = false;
            bntLamMoi.Click += bntLamMoi_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(18, 294);
            label8.Name = "label8";
            label8.Size = new Size(70, 17);
            label8.TabIndex = 7;
            label8.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(94, 293);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(200, 23);
            txtTimKiem.TabIndex = 8;
            txtTimKiem.Text = "Nhập mssv hoặc họ tên";
            txtTimKiem.TextChanged += textBox4_TextChanged;
            // 
            // lvDSSV
            // 
            lvDSSV.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            lvDSSV.FullRowSelect = true;
            lvDSSV.GridLines = true;
            lvDSSV.Location = new Point(18, 322);
            lvDSSV.Name = "lvDSSV";
            lvDSSV.Size = new Size(563, 201);
            lvDSSV.TabIndex = 9;
            lvDSSV.UseCompatibleStateImageBehavior = false;
            lvDSSV.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Mã SV";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Họ và tên";
            columnHeader2.Width = 130;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Ngày sinh";
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Giới tính";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Khoa";
            columnHeader5.Width = 150;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Điểm TB";
            // 
            // lbTongSv
            // 
            lbTongSv.AutoSize = true;
            lbTongSv.ForeColor = Color.Blue;
            lbTongSv.Location = new Point(18, 531);
            lbTongSv.Name = "lbTongSv";
            lbTongSv.Size = new Size(106, 15);
            lbTongSv.TabIndex = 14;
            lbTongSv.Text = "Tổng số sinh viên: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(589, 555);
            Controls.Add(lbTongSv);
            Controls.Add(lvDSSV);
            Controls.Add(txtTimKiem);
            Controls.Add(label8);
            Controls.Add(bntLamMoi);
            Controls.Add(bntXoa);
            Controls.Add(bntCapNhat);
            Controls.Add(bntThem);
            Controls.Add(ThongTinSV);
            Name = "Form1";
            Text = "Quản lý sinh viên";
            ThongTinSV.ResumeLayout(false);
            ThongTinSV.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMSSV;
        private GroupBox ThongTinSV;
        private ComboBox cbKhoa;
        private RadioButton rdbNu;
        private RadioButton rdbNam;
        private DateTimePicker NgaySinh;
        private TextBox txtDTB;
        private TextBox txtHoTen;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button bntThem;
        private Button bntCapNhat;
        private Button bntXoa;
        private Button bntLamMoi;
        private Label label8;
        private TextBox txtTimKiem;
        private ListView lvDSSV;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private Label lbTongSv;
    }
}
