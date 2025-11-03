using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBH_2
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            LoadPersonalInfo();
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {

        }
        private void LoadPersonalInfo()
        {
            // Thay thông tin bên dưới bằng thông tin cá nhân bạn
            lblFullName.Text = "Họ và tên: TRẦN LÊ HIẾU GIANG";
            lblSex.Text = "Giới tính: Nữ";
            lblId.Text = "MSSV: 31231027369";
            lblCourse.Text = "Khoá - Lớp: DHCQK49 - BI0001";
            lblExcercise.Text = "Phát triển ứng dụng Desktop - Thực hiện bài lab 4 QLBH";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
