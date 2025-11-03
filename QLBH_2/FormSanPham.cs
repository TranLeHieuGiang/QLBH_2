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
    public partial class FormSanPham : Form
    {
        private string sqliteConnString;
        DataTable dtSanPham = null;
        public FormSanPham(string connString)
        {
            InitializeComponent();
            sqliteConnString = connString;
        }

        private void FormSanPham_Load(object sender, EventArgs e)
        {
            TimKiem("");
        }

        void TimKiem(string keyword)
        {
            // kiểm tra file db tồn tại (nếu connection string chứa path)
            var dbPath = GetDataSourcePathFromConnectionString(sqliteConnString);
            if (!string.IsNullOrEmpty(dbPath) && !File.Exists(dbPath))
            {
                MessageBox.Show($"Không tìm thấy file CSDL: {dbPath}\nVui lòng tạo hoặc copy QLBH.db vào thư mục ứng dụng.", "Database not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqliteConnection(sqliteConnString))
                {
                    conn.Open();

                    // Bật ràng buộc FK (nếu cần)
                    using (var pragma = conn.CreateCommand())
                    {
                        pragma.CommandText = "PRAGMA foreign_keys = ON;";
                        pragma.ExecuteNonQuery();
                    }

                    using (var cmd = conn.CreateCommand())
                    {
                        if (!string.IsNullOrEmpty(keyword))
                        {
                            cmd.CommandText = "SELECT MaSP, TenSP, DVTinh, DonGia, MaLoai FROM SanPham WHERE TenSP LIKE @kw COLLATE NOCASE;";
                            cmd.Parameters.AddWithValue("@kw", "%" + keyword.Trim() + "%");
                        }
                        else
                        {
                            cmd.CommandText = "SELECT MaSP, TenSP, DVTinh, DonGia, MaLoai FROM SanPham;";
                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            dtSanPham = new DataTable();
                            dtSanPham.Load(reader);
                        }
                    }

                    conn.Close();
                }

                // Bind lên DataGridView
                dgSanPham.DataSource = dtSanPham;

                // Thiết lập header (nếu có đủ cột)
                try
                {
                    if (dgSanPham.Columns.Count >= 5)
                    {
                        dgSanPham.Columns[0].HeaderText = "Mã sản phẩm";
                        dgSanPham.Columns[1].HeaderText = "Tên sản phẩm";
                        dgSanPham.Columns[2].HeaderText = "Đơn vị tính";
                        dgSanPham.Columns[3].HeaderText = "Đơn giá";
                        dgSanPham.Columns[4].HeaderText = "Mã loại sản phẩm";
                    }
                }
                catch { /* im lặng nếu không đủ cột */ }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Lỗi SQLite khi lấy dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            TimKiem(txtKeyWord.Text);
        }

        private string GetDataSourcePathFromConnectionString(string connStr)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(connStr))
                    return null; // nếu chưa có connection string thì trả về null ngay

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
