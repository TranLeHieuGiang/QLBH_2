namespace QLBH_2
{
    partial class FormSanPham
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
            label2 = new Label();
            txtKeyWord = new TextBox();
            button1 = new Button();
            dgSanPham = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgSanPham).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 78);
            label2.Name = "label2";
            label2.Size = new Size(154, 15);
            label2.TabIndex = 0;
            label2.Text = "Nhập tên sản phẩm cần tìm";
            // 
            // txtKeyWord
            // 
            txtKeyWord.Location = new Point(241, 75);
            txtKeyWord.Name = "txtKeyWord";
            txtKeyWord.Size = new Size(320, 23);
            txtKeyWord.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(611, 76);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Tìm";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dgSanPham
            // 
            dgSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgSanPham.Location = new Point(125, 127);
            dgSanPham.Name = "dgSanPham";
            dgSanPham.Size = new Size(528, 249);
            dgSanPham.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 19);
            label1.Name = "label1";
            label1.Size = new Size(214, 30);
            label1.TabIndex = 4;
            label1.Text = "Danh mục sản phẩm";
            // 
            // FormSanPham
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(dgSanPham);
            Controls.Add(button1);
            Controls.Add(txtKeyWord);
            Controls.Add(label2);
            Name = "FormSanPham";
            Text = "FormSanPham";
            Load += FormSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)dgSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private TextBox txtKeyWord;
        private Button button1;
        private DataGridView dgSanPham;
        private Label label1;
    }
}