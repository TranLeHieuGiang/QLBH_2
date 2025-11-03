namespace QLBH_2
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
            taoCSDL = new Button();
            taoDL = new Button();
            btnAbout = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            SuspendLayout();
            // 
            // taoCSDL
            // 
            taoCSDL.Location = new Point(119, 26);
            taoCSDL.Name = "taoCSDL";
            taoCSDL.Size = new Size(75, 23);
            taoCSDL.TabIndex = 0;
            taoCSDL.Text = "Tạo CSDL";
            taoCSDL.UseVisualStyleBackColor = true;
            taoCSDL.Click += taoCSDL_Click;
            // 
            // taoDL
            // 
            taoDL.Location = new Point(261, 26);
            taoDL.Name = "taoDL";
            taoDL.Size = new Size(75, 23);
            taoDL.TabIndex = 1;
            taoDL.Text = "Tạo dữ liệu";
            taoDL.UseVisualStyleBackColor = true;
            taoDL.Click += taoDL_Click;
            // 
            // btnAbout
            // 
            btnAbout.Location = new Point(143, 117);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(119, 44);
            btnAbout.TabIndex = 2;
            btnAbout.Text = "About Form";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // button1
            // 
            button1.Location = new Point(332, 117);
            button1.Name = "button1";
            button1.Size = new Size(119, 44);
            button1.TabIndex = 3;
            button1.Text = "Sản phẩm";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(500, 117);
            button2.Name = "button2";
            button2.Size = new Size(119, 44);
            button2.TabIndex = 4;
            button2.Text = "Loại sản phẩm";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(197, 197);
            button3.Name = "button3";
            button3.Size = new Size(151, 63);
            button3.TabIndex = 5;
            button3.Text = "Lọc sản phẩm theo loại sản phẩm";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(197, 297);
            button4.Name = "button4";
            button4.Size = new Size(151, 66);
            button4.TabIndex = 6;
            button4.Text = "TreeView và DataGridView";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(421, 197);
            button5.Name = "button5";
            button5.Size = new Size(153, 63);
            button5.TabIndex = 7;
            button5.Text = "Dữ liệu phân trang";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(421, 297);
            button6.Name = "button6";
            button6.Size = new Size(153, 66);
            button6.TabIndex = 8;
            button6.Text = "Form quản lý sản phẩm";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btnAbout);
            Controls.Add(taoDL);
            Controls.Add(taoCSDL);
            Name = "Form1";
            Text = "QLBH";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button taoCSDL;
        private Button taoDL;
        private Button btnAbout;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
    }
}
