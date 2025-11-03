namespace QLBH_2
{
    partial class TreeView_DGV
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
            label1 = new Label();
            label2 = new Label();
            trvLoaiSanPham = new TreeView();
            dgSanPham = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgSanPham).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(57, 60);
            label1.Name = "label1";
            label1.Size = new Size(111, 21);
            label1.TabIndex = 0;
            label1.Text = "Loại sản phẩm";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(340, 60);
            label2.Name = "label2";
            label2.Size = new Size(80, 21);
            label2.TabIndex = 1;
            label2.Text = "Sản phẩm";
            // 
            // trvLoaiSanPham
            // 
            trvLoaiSanPham.Location = new Point(57, 106);
            trvLoaiSanPham.Name = "trvLoaiSanPham";
            trvLoaiSanPham.Size = new Size(164, 257);
            trvLoaiSanPham.TabIndex = 2;
            trvLoaiSanPham.AfterSelect += trvLoaiSanPham_AfterSelect;
            // 
            // dgSanPham
            // 
            dgSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgSanPham.Location = new Point(289, 106);
            dgSanPham.Name = "dgSanPham";
            dgSanPham.Size = new Size(465, 257);
            dgSanPham.TabIndex = 3;
            // 
            // TreeView_DGV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgSanPham);
            Controls.Add(trvLoaiSanPham);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "TreeView_DGV";
            Text = "TreeView_DGV";
            Load += TreeView_DGV_Load;
            ((System.ComponentModel.ISupportInitialize)dgSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TreeView trvLoaiSanPham;
        private DataGridView dgSanPham;
    }
}