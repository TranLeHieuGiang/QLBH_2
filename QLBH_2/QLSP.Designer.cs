namespace QLBH_2
{
    partial class QLSP
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cboLoaiSP = new ComboBox();
            txtDonGia = new TextBox();
            txtDVT = new TextBox();
            txtTenSP = new TextBox();
            txtMaSP = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btThem = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            dgSanPham = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgSanPham).BeginInit();
            SuspendLayout();
            // 
            // cboLoaiSP
            // 
            cboLoaiSP.FormattingEnabled = true;
            cboLoaiSP.Location = new Point(207, 239);
            cboLoaiSP.Name = "cboLoaiSP";
            cboLoaiSP.Size = new Size(121, 23);
            cboLoaiSP.TabIndex = 19;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(207, 194);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(147, 23);
            txtDonGia.TabIndex = 18;
            // 
            // txtDVT
            // 
            txtDVT.Location = new Point(207, 140);
            txtDVT.Name = "txtDVT";
            txtDVT.Size = new Size(147, 23);
            txtDVT.TabIndex = 17;
            // 
            // txtTenSP
            // 
            txtTenSP.Location = new Point(207, 94);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(234, 23);
            txtTenSP.TabIndex = 16;
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(207, 43);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Size = new Size(147, 23);
            txtMaSP.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(58, 239);
            label5.Name = "label5";
            label5.Size = new Size(87, 15);
            label5.TabIndex = 14;
            label5.Text = "Loại sản phẩm:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(58, 194);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 13;
            label4.Text = "Đơn giá:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 143);
            label3.Name = "label3";
            label3.Size = new Size(68, 15);
            label3.TabIndex = 12;
            label3.Text = "Đơn vị tính:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 94);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 11;
            label2.Text = "Tên sản phẩm:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 46);
            label1.Name = "label1";
            label1.Size = new Size(82, 15);
            label1.TabIndex = 10;
            label1.Text = "Mã sản phẩm:";
            // 
            // btThem
            // 
            btThem.Location = new Point(523, 47);
            btThem.Name = "btThem";
            btThem.Size = new Size(75, 23);
            btThem.TabIndex = 20;
            btThem.Text = "Thêm";
            btThem.UseVisualStyleBackColor = true;
            btThem.Click += btThem_Click;
            // 
            // button2
            // 
            button2.Location = new Point(523, 107);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 21;
            button2.Text = "Lưu";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(650, 107);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 22;
            button3.Text = "Xoá";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(650, 47);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 23;
            button4.Text = "Sửa";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // dgSanPham
            // 
            dgSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgSanPham.Location = new Point(103, 288);
            dgSanPham.Name = "dgSanPham";
            dgSanPham.Size = new Size(622, 150);
            dgSanPham.TabIndex = 24;
            dgSanPham.RowEnter += dgSanPham_RowEnter;
            // 
            // QLSP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgSanPham);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btThem);
            Controls.Add(cboLoaiSP);
            Controls.Add(txtDonGia);
            Controls.Add(txtDVT);
            Controls.Add(txtTenSP);
            Controls.Add(txtMaSP);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "QLSP";
            Text = "QLSP";
            Load += QLSP_Load;
            ((System.ComponentModel.ISupportInitialize)dgSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboLoaiSP;
        private TextBox txtDonGia;
        private TextBox txtDVT;
        private TextBox txtTenSP;
        private TextBox txtMaSP;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btThem;
        private Button button2;
        private Button button3;
        private Button button4;
        private DataGridView dgSanPham;
    }
}