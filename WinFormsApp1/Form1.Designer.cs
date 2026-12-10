namespace WinFormsApp1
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
            btnCong = new Button();
            label1 = new Label();
            txtSo1 = new TextBox();
            label2 = new Label();
            txtSo2 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            lblKetQua = new Label();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            lstLichSu = new ListBox();
            btnXoaLichSu = new Button();
            SuspendLayout();
            // 
            // btnCong
            // 
            btnCong.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCong.ForeColor = SystemColors.ControlText;
            btnCong.Location = new Point(35, 144);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(71, 59);
            btnCong.TabIndex = 0;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnPhepTinh_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 42);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 1;
            label1.Text = "Số thứ 1:";
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(91, 39);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(141, 23);
            txtSo1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 85);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 3;
            label2.Text = "Số thứ 2:";
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(91, 85);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(141, 23);
            txtSo2.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 272);
            label3.Name = "label3";
            label3.Size = new Size(98, 15);
            label3.TabIndex = 5;
            label3.Text = "Lịch sử tính toán:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(-183, 128);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 6;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(35, 226);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(50, 15);
            lblKetQua.TabIndex = 11;
            lblKetQua.Text = "Kết quả:";
            // 
            // btnTru
            // 
            btnTru.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTru.Location = new Point(149, 144);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(71, 59);
            btnTru.TabIndex = 12;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnPhepTinh_Click;
            // 
            // btnNhan
            // 
            btnNhan.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNhan.Location = new Point(255, 144);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(71, 59);
            btnNhan.TabIndex = 13;
            btnNhan.Text = "×";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnPhepTinh_Click;
            // 
            // btnChia
            // 
            btnChia.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChia.Location = new Point(370, 144);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(71, 59);
            btnChia.TabIndex = 14;
            btnChia.Text = "÷";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnPhepTinh_Click;
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(35, 290);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(430, 124);
            lstLichSu.TabIndex = 15;
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Location = new Point(359, 217);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(93, 32);
            btnXoaLichSu.TabIndex = 16;
            btnXoaLichSu.Text = "Xóa lịch sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 450);
            Controls.Add(btnXoaLichSu);
            Controls.Add(lstLichSu);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(lblKetQua);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(txtSo2);
            Controls.Add(label2);
            Controls.Add(txtSo1);
            Controls.Add(label1);
            Controls.Add(btnCong);
            Name = "Form1";
            Text = "Máy tính";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCong;
        private Label label1;
        private TextBox txtSo1;
        private Label label2;
        private TextBox txtSo2;
        private Label label3;
        private TextBox textBox3;
        private Label lblKetQua;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private ListBox lstLichSu;
        private Button btnXoaLichSu;
    }
}
