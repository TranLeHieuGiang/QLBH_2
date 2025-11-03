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
    public partial class Filter : Form
    {
        // Chuỗi kết nối SQLite
        private string sqliteConnString;
        public Filter(string connString)
        {
            InitializeComponent();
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

        private void Filter_Load(object sender, EventArgs e)
        {
            LoadLoaiSanPham();
        }

        private void LoadLoaiSanPham()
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

                    // bật ràng buộc khoá ngoại
                    using (var pragma = conn.CreateCommand())
                    {
                        pragma.CommandText = "PRAGMA foreign_keys = ON;";
                        pragma.ExecuteNonQuery();
                    }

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
            catch (Exception ex)
            {
                MessageBox.Show("Không lấy được dữ liệu loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSanPham(string maLoai)
        {
            try
            {
                using (var conn = new SqliteConnection(sqliteConnString))
                {
                    conn.Open();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT MaSP, TenSP, DVTinh, DonGia, MaLoai FROM SanPham WHERE MaLoai = @ml;";
                        cmd.Parameters.AddWithValue("@ml", maLoai);

                        using (var reader = cmd.ExecuteReader())
                        {
                            DataTable dtSP = new DataTable();
                            dtSP.Load(reader);
                            dgSanPham.DataSource = dtSP;
                        }
                    }

                    conn.Close();
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Lỗi SQLite khi tải sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lấy được dữ liệu sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cboLoaiSP.SelectedValue != null)
            {
                string maLoai = cboLoaiSP.SelectedValue.ToString();
                LoadSanPham(maLoai);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm trước khi lọc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
