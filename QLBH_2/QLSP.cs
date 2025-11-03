using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBH_2
{
    public partial class QLSP : Form
    {
        // Chuỗi kết nối SQLite
        private string sqliteConnString;
        public QLSP(string connString)
        {
            InitializeComponent();
            // Lấy chuỗi kết nối từ Form1 nếu có
            try
            {
                if (!string.IsNullOrEmpty(Form1.SQLiteConnString))
                    sqliteConnString = Form1.SQLiteConnString;
                else
                    sqliteConnString = $"Data Source={System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "QLBH.db")}";

            }
            catch
            {
                sqliteConnString = $"Data Source={System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "QLBH.db")}";

            }
        }

        private void QLSP_Load(object sender, EventArgs e)
        {
            LoadLoaiSanPham();
            LoadSanPham();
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
                MessageBox.Show("Lỗi khi tải loại sản phẩm: " + ex.Message);
            }
        }

        private void LoadSanPham()
        {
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
                            DataTable dtSP = new DataTable();
                            dtSP.Load(reader);
                            dgSanPham.DataSource = dtSP;

                            if (dgSanPham.Columns.Count >= 5)
                            {
                                dgSanPham.Columns[0].HeaderText = "Mã SP";
                                dgSanPham.Columns[1].HeaderText = "Tên SP";
                                dgSanPham.Columns[2].HeaderText = "ĐVT";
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
                MessageBox.Show("Lỗi khi tải sản phẩm: " + ex.Message);
            }
        }

        private void dgSanPham_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgSanPham.Rows[e.RowIndex].Cells.Count >= 5)
            {
                txtMaSP.Text = dgSanPham.Rows[e.RowIndex].Cells[0].Value?.ToString();
                txtTenSP.Text = dgSanPham.Rows[e.RowIndex].Cells[1].Value?.ToString();
                txtDVT.Text = dgSanPham.Rows[e.RowIndex].Cells[2].Value?.ToString();
                txtDonGia.Text = dgSanPham.Rows[e.RowIndex].Cells[3].Value?.ToString();
                cboLoaiSP.SelectedValue = dgSanPham.Rows[e.RowIndex].Cells[4].Value?.ToString();
            }
        }

        private void btThem_Click(object sender, EventArgs e)
        {
            txtMaSP.Enabled = true;
            txtMaSP.Text = "";
            txtTenSP.Text = "";
            txtDVT.Text = "";
            txtDonGia.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Nút Lưu (Thêm)
            try
            {
                using (var conn = new SqliteConnection(sqliteConnString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            INSERT INTO SanPham (MaSP, TenSP, DVTinh, DonGia, MaLoai)
                            VALUES (@MaSP, @TenSP, @DVTinh, @DonGia, @MaLoai);";
                        cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());
                        cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim());
                        cmd.Parameters.AddWithValue("@DVTinh", txtDVT.Text.Trim());
                        cmd.Parameters.AddWithValue("@DonGia", Convert.ToInt32(txtDonGia.Text.Trim()));
                        cmd.Parameters.AddWithValue("@MaLoai", cboLoaiSP.SelectedValue.ToString());

                        int kq = cmd.ExecuteNonQuery();
                        if (kq > 0)
                            MessageBox.Show("Lưu thành công!");
                        else
                            MessageBox.Show("Không lưu được!");
                    }
                    conn.Close();
                }

                LoadSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Nút Cập nhật
            try
            {
                using (var conn = new SqliteConnection(sqliteConnString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            UPDATE SanPham 
                            SET TenSP = @TenSP, DVTinh = @DVTinh, DonGia = @DonGia, MaLoai = @MaLoai
                            WHERE MaSP = @MaSP;";
                        cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim());
                        cmd.Parameters.AddWithValue("@DVTinh", txtDVT.Text.Trim());
                        cmd.Parameters.AddWithValue("@DonGia", Convert.ToInt32(txtDonGia.Text.Trim()));
                        cmd.Parameters.AddWithValue("@MaLoai", cboLoaiSP.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());

                        int kq = cmd.ExecuteNonQuery();
                        if (kq > 0)
                            MessageBox.Show("Cập nhật thành công!");
                        else
                            MessageBox.Show("Không có bản ghi nào được cập nhật!");
                    }
                    conn.Close();
                }

                LoadSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật sản phẩm: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Nút Xóa
            try
            {
                string maSP = txtMaSP.Text.Trim();
                if (string.IsNullOrEmpty(maSP))
                {
                    MessageBox.Show("Chưa chọn sản phẩm để xóa!");
                    return;
                }

                var confirm = MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (confirm != DialogResult.Yes)
                    return;

                using (var conn = new SqliteConnection(sqliteConnString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM SanPham WHERE MaSP = @MaSP;";
                        cmd.Parameters.AddWithValue("@MaSP", maSP);
                        int kq = cmd.ExecuteNonQuery();
                        if (kq > 0)
                            MessageBox.Show("Xóa thành công!");
                        else
                            MessageBox.Show("Không có bản ghi nào được xóa!");
                    }
                    conn.Close();
                }

                LoadSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message);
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
                            val = Path.Combine(System.Windows.Forms.Application.StartupPath, val);
                        return val;
                    }
                }
            }
            catch { }
            return null;
        }
    }
}
