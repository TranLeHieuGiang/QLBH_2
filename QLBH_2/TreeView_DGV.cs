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
    public partial class TreeView_DGV : Form
    {
        // Chuỗi kết nối SQLite
        private string sqliteConnString;
        public TreeView_DGV(string connString)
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

        private void TreeView_DGV_Load(object sender, EventArgs e)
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

                    // bật khóa ngoại
                    using (var pragma = conn.CreateCommand())
                    {
                        pragma.CommandText = "PRAGMA foreign_keys = ON;";
                        pragma.ExecuteNonQuery();
                    }

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT MaLoai, TenLoai FROM LoaiSanPham ORDER BY TenLoai;";

                        using (var reader = cmd.ExecuteReader())
                        {
                            trvLoaiSanPham.Nodes.Clear();
                            while (reader.Read())
                            {
                                TreeNode node = new TreeNode
                                {
                                    Text = reader["TenLoai"].ToString(),
                                    Tag = reader["MaLoai"].ToString()
                                };
                                trvLoaiSanPham.Nodes.Add(node);
                            }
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

                            if (dgSanPham.Columns.Count >= 5)
                            {
                                dgSanPham.Columns[0].HeaderText = "Mã sản phẩm";
                                dgSanPham.Columns[1].HeaderText = "Tên sản phẩm";
                                dgSanPham.Columns[2].HeaderText = "Đơn vị tính";
                                dgSanPham.Columns[3].HeaderText = "Đơn giá";
                                dgSanPham.Columns[4].HeaderText = "Mã loại";
                            }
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


        private void trvLoaiSanPham_AfterSelect(object sender, TreeViewEventArgs e)
        {
            LoadSanPham(trvLoaiSanPham.SelectedNode.Tag.ToString());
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