using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace QLBH_2
{
    public partial class phantrang : Form
    {
        // Chuỗi kết nối SQLite
        private string sqliteConnString;

        // Bảng chứa dữ liệu Sản phẩm
        private DataTable dtSP;
        // Vị trí hiện tại trong bảng
        private int vitri = -1;
        public phantrang(string connString)
        {
            InitializeComponent();
            // Lấy connection string từ Form1 nếu có
            try
            {
                if (!string.IsNullOrEmpty(Form1.SQLiteConnString))
                    sqliteConnString = Form1.SQLiteConnString;
                else
                    sqliteConnString = $"Data Source={Path.Combine(Application.StartupPath, "QLBH.db")}";
            }
            catch
            {
                sqliteConnString = $"Data Source={Path.Combine(Application.StartupPath, "QLBH.db")}";
            }
        }

        private void phantrang_Load(object sender, EventArgs e)
        {
            LoadSanPham();
            LoadLoaiSanPham();

            if (dtSP != null && dtSP.Rows.Count > 0)
                btFirst.PerformClick(); // chọn dòng đầu tiên khi mở form
        }
        private void LoadSanPham()
        {
            var dbPath = GetDataSourcePathFromConnectionString(sqliteConnString);
            if (!string.IsNullOrEmpty(dbPath) && !File.Exists(dbPath))
            {
                MessageBox.Show($"Không tìm thấy file cơ sở dữ liệu: {dbPath}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new SqliteConnection(sqliteConnString))
                {
                    conn.Open();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT MaSP, TenSP, DVTinh, DonGia, MaLoai FROM SanPham;";
                        using (var reader = cmd.ExecuteReader())
                        {
                            dtSP = new DataTable();
                            dtSP.Load(reader);
                        }
                    }

                    conn.Close();
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Lỗi SQLite khi tải dữ liệu sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLoaiSanPham()
        {
            try
            {
                using (var conn = new SqliteConnection(sqliteConnString))
                {
                    conn.Open();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT MaLoai, TenLoai FROM LoaiSanPham;";
                        using (var reader = cmd.ExecuteReader())
                        {
                            DataTable dtLoai = new DataTable();
                            dtLoai.Load(reader);

                            cboLoaiSP.DataSource = dtLoai;
                            cboLoaiSP.DisplayMember = "TenLoai";
                            cboLoaiSP.ValueMember = "MaLoai";
                        }
                    }

                    conn.Close();
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Lỗi SQLite khi tải loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btFirst_Click(object sender, EventArgs e)
        {
            if (dtSP == null || dtSP.Rows.Count == 0) return;
            vitri = 0;
            HienThiSanPham();
        }

        private void btPrevious_Click(object sender, EventArgs e)
        {
            if (dtSP == null || dtSP.Rows.Count == 0) return;
            vitri--;
            if (vitri < 0)
                vitri = 0;
            HienThiSanPham();
        }

        private void btNext_Click(object sender, EventArgs e)
        {
            if (dtSP == null || dtSP.Rows.Count == 0) return;
            vitri++;
            if (vitri >= dtSP.Rows.Count)
                vitri = dtSP.Rows.Count - 1;
            HienThiSanPham();
        }

        private void btLast_Click(object sender, EventArgs e)
        {
            if (dtSP == null || dtSP.Rows.Count == 0) return;
            vitri = dtSP.Rows.Count - 1;
            HienThiSanPham();
        }

        private void HienThiSanPham()
        {
            if (vitri < 0 || vitri >= dtSP.Rows.Count) return;

            DataRow row = dtSP.Rows[vitri];
            txtMaSP.Text = row["MaSP"].ToString();
            txtTenSP.Text = row["TenSP"].ToString();
            txtDVT.Text = row["DVTinh"].ToString();
            txtDonGia.Text = row["DonGia"].ToString();
            cboLoaiSP.SelectedValue = row["MaLoai"].ToString();
        }

        private string GetDataSourcePathFromConnectionString(string connStr)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(connStr))
                    return null;

                var parts = connStr.Split(';')
                                   .Select(p => p.Trim())
                                   .Where(p => p.Length > 0)
                                   .ToArray();
                foreach (var p in parts)
                {
                    if (p.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
                    {
                        var val = p.Substring("Data Source=".Length).Trim();
                        if (!Path.IsPathRooted(val))
                            val = Path.Combine(Application.StartupPath, val);
                        return val;
                    }
                }
            }
            catch { }
            return null;
        }

    }
}
