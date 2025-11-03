namespace QLBH_2
{
    partial class FormLoaiSanPham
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
            lstSanPham = new ListBox();
            button1 = new Button();
            cbbSanPham = new ComboBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // lstSanPham
            // 
            lstSanPham.FormattingEnabled = true;
            lstSanPham.ItemHeight = 15;
            lstSanPham.Location = new Point(93, 73);
            lstSanPham.Name = "lstSanPham";
            lstSanPham.Size = new Size(429, 199);
            lstSanPham.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(582, 85);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "Thoát";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // cbbSanPham
            // 
            cbbSanPham.FormattingEnabled = true;
            cbbSanPham.Location = new Point(93, 319);
            cbbSanPham.Name = "cbbSanPham";
            cbbSanPham.Size = new Size(429, 23);
            cbbSanPham.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(61, 21);
            label1.Name = "label1";
            label1.Size = new Size(214, 30);
            label1.TabIndex = 3;
            label1.Text = "Danh mục sản phẩm";
            // 
            // FormLoaiSanPham
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(cbbSanPham);
            Controls.Add(button1);
            Controls.Add(lstSanPham);
            Name = "FormLoaiSanPham";
            Text = "FormLoaiSanPham";
            FormClosing += FormLoaiSanPham_FormClosing;
            Load += FormLoaiSanPham_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstSanPham;
        private Button button1;
        private ComboBox cbbSanPham;
        private Label label1;
    }
}