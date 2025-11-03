namespace QLBH_2
{
    partial class AboutForm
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
            groupBox1 = new GroupBox();
            lblExcercise = new Label();
            lblCourse = new Label();
            lblId = new Label();
            lblSex = new Label();
            lblFullName = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblExcercise);
            groupBox1.Controls.Add(lblCourse);
            groupBox1.Controls.Add(lblId);
            groupBox1.Controls.Add(lblSex);
            groupBox1.Controls.Add(lblFullName);
            groupBox1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(121, 55);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(507, 295);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin cá nhân";
            // 
            // lblExcercise
            // 
            lblExcercise.AutoSize = true;
            lblExcercise.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExcercise.Location = new Point(28, 223);
            lblExcercise.Name = "lblExcercise";
            lblExcercise.Size = new Size(57, 21);
            lblExcercise.TabIndex = 4;
            lblExcercise.Text = "Bài tập";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCourse.Location = new Point(28, 184);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(72, 21);
            lblCourse.TabIndex = 3;
            lblCourse.Text = "Khoá lớp";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblId.Location = new Point(28, 140);
            lblId.Name = "lblId";
            lblId.Size = new Size(52, 21);
            lblId.TabIndex = 2;
            lblId.Text = "MSSV";
            // 
            // lblSex
            // 
            lblSex.AutoSize = true;
            lblSex.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSex.Location = new Point(28, 102);
            lblSex.Name = "lblSex";
            lblSex.Size = new Size(70, 21);
            lblSex.TabIndex = 1;
            lblSex.Text = "Giới tính";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(28, 60);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(76, 21);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "Họ và tên";
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "AboutForm";
            Text = "AboutForm";
            Load += AboutForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Label lblSex;
        private Label lblFullName;
        private Label lblExcercise;
        private Label lblCourse;
        private Label lblId;
    }
}