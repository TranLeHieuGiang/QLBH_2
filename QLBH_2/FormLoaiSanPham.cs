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
    public partial class FormLoaiSanPham : Form
    {
        // Chuỗi kết nối SQLite
        private string sqliteConnString;

        // Đối tượng chứa dữ liệu
        private DataTable dtLoaiSanPham = null;
        public FormLoaiSanPham(string connString)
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

        private void FormLoaiSanPham_Load(object sender, EventArgs e)
        {
            LoadSanPham();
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

                    using (var pragma = conn.CreateCommand())
                    {
                        pragma.CommandText = "PRAGMA foreign_keys = ON;";
                        pragma.ExecuteNonQuery();
                    }

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT MaSP, TenSP, DVTinh, DonGia, MaLoai FROM SanPham;";
                        using (var reader = cmd.ExecuteReader())
                        {
                            dtLoaiSanPham = new DataTable();
                            dtLoaiSanPham.Load(reader);
                        }
                    }

                    conn.Close();
                }

                // Đưa dữ liệu lên ListBox
                lstSanPham.DataSource = dtLoaiSanPham;
                lstSanPham.DisplayMember = "TenSP";
                lstSanPham.ValueMember = "MaSP";

                // Đưa dữ liệu lên ComboBox
                cbbSanPham.DataSource = dtLoaiSanPham.Copy();
                cbbSanPham.DisplayMember = "TenSP";
                cbbSanPham.ValueMember = "MaSP";
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Lỗi SQLite khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lấy được dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormLoaiSanPham_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (dtLoaiSanPham != null)
            {
                dtLoaiSanPham.Dispose();
                dtLoaiSanPham = null;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Xác nhận thoát
            var traloi = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (traloi == DialogResult.OK)
                this.Close();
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
