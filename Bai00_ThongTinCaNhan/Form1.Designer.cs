namespace Bai00_ThongTinCaNhan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtHoTen = new TextBox();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            chkTheThao = new CheckBox();
            chkAmNhac = new CheckBox();
            chkGame = new CheckBox();
            dtpNgaySinh = new DateTimePicker();
            btnXacNhan = new Button();
            lblKetQua = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 89);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 0;
            label1.Text = "Họ và tên:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 148);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 1;
            label2.Text = "Giới tính:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 201);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 2;
            label3.Text = "Ngày sinh:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 257);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 3;
            label4.Text = "Sở thích:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 436);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 4;
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 481);
            label6.Name = "label6";
            label6.Size = new Size(0, 15);
            label6.TabIndex = 5;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(74, 86);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(218, 23);
            txtHoTen.TabIndex = 6;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(74, 148);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 7;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(189, 148);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 8;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // chkTheThao
            // 
            chkTheThao.AutoSize = true;
            chkTheThao.Location = new Point(74, 257);
            chkTheThao.Name = "chkTheThao";
            chkTheThao.Size = new Size(73, 19);
            chkTheThao.TabIndex = 9;
            chkTheThao.Text = "Thể thao";
            chkTheThao.UseVisualStyleBackColor = true;
            // 
            // chkAmNhac
            // 
            chkAmNhac.AutoSize = true;
            chkAmNhac.Location = new Point(74, 282);
            chkAmNhac.Name = "chkAmNhac";
            chkAmNhac.Size = new Size(74, 19);
            chkAmNhac.TabIndex = 10;
            chkAmNhac.Text = "Âm nhạc";
            chkAmNhac.UseVisualStyleBackColor = true;
            // 
            // chkGame
            // 
            chkGame.AutoSize = true;
            chkGame.Location = new Point(74, 307);
            chkGame.Name = "chkGame";
            chkGame.Size = new Size(57, 19);
            chkGame.TabIndex = 11;
            chkGame.Text = "Game";
            chkGame.UseVisualStyleBackColor = true;
            chkGame.CheckedChanged += checkBox3_CheckedChanged;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(74, 201);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(200, 23);
            dtpNgaySinh.TabIndex = 12;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.Silver;
            btnXacNhan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXacNhan.ForeColor = Color.Red;
            btnXacNhan.Location = new Point(74, 332);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(173, 60);
            btnXacNhan.TabIndex = 13;
            btnXacNhan.Text = "Xác nhận ";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(32, 451);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(22, 15);
            lblKetQua.TabIndex = 14;
            lblKetQua.Text = "---";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(371, 532);
            Controls.Add(lblKetQua);
            Controls.Add(btnXacNhan);
            Controls.Add(dtpNgaySinh);
            Controls.Add(chkGame);
            Controls.Add(chkAmNhac);
            Controls.Add(chkTheThao);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(txtHoTen);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Thông tin cá nhân";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtHoTen;
        private RadioButton radioButton1;
        private RadioButton rdoNu;
        private CheckBox chkTheThao;
        private CheckBox chkAmNhac;
        private CheckBox chkGame;
        private DateTimePicker dtpNgaySinh;
        private Button btnXacNhan;
        private RadioButton rdoNam;
        private Label lblKetQua;
    }
}
