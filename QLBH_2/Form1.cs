using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace QLBH_2
{
    public partial class Form1 : Form
    {
        string dbFile = "QLBH.db";
        string connString = "Data Source=QLBH.db";
        public static string SQLiteConnString = $"Data Source={System.IO.Path.Combine(Application.StartupPath, "QLBH.db")}";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            using (var f = new AboutForm())
            {
                f.ShowDialog(); // modal dialog
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (var f = new FormLoaiSanPham(SQLiteConnString)) f.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var f = new FormSanPham(SQLiteConnString)) f.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (var f = new Filter(SQLiteConnString)) f.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (var f = new TreeView_DGV(SQLiteConnString)) f.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (var f = new phantrang(SQLiteConnString)) f.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            using (var f = new QLSP(SQLiteConnString)) f.ShowDialog();
        }

        private void taoCSDL_Click(object sender, EventArgs e)
        {
            using (var conn = new SqliteConnection(connString))
            {
                conn.Open();

                using (var cmdPragma = conn.CreateCommand())
                {
                    cmdPragma.CommandText = "PRAGMA foreign_keys = ON;";
                    cmdPragma.ExecuteNonQuery();
                }

                using (var tx = conn.BeginTransaction())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;

                    // LoaiSanPham
                    cmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS LoaiSanPham (
                            MaLoai TEXT PRIMARY KEY,
                            TenLoai TEXT
                        );";
                    cmd.ExecuteNonQuery();

                    // SanPham
                    cmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS SanPham (
                            MaSP TEXT PRIMARY KEY,
                            TenSP TEXT NOT NULL,
                            DVTinh TEXT,
                            DonGia INTEGER,
                            MaLoai TEXT NOT NULL,
                            FOREIGN KEY (MaLoai) REFERENCES LoaiSanPham (MaLoai)
                        );";
                    cmd.ExecuteNonQuery();
                    tx.Commit();
                }

                conn.Close();
            }
        }

        private void taoDL_Click(object sender, EventArgs e)
        {
            using (var connection = new SqliteConnection(connString))
            {
                connection.Open();

                // Bật FK trong SQLite
                using (var pragma = connection.CreateCommand())
                {
                    pragma.CommandText = "PRAGMA foreign_keys = ON;";
                    pragma.ExecuteNonQuery();
                }

                using (var transaction = connection.BeginTransaction())
                {
                    // --- 1) Seed LoaiSanPham nếu rỗng ---
                    using (var countCmd = connection.CreateCommand())
                    {
                        countCmd.Transaction = transaction;
                        countCmd.CommandText = "SELECT COUNT(1) FROM LoaiSanPham;";
                        long cnt = (long)countCmd.ExecuteScalar();

                        if (cnt == 0)
                        {
                            using (var insertCmd = connection.CreateCommand())
                            {
                                insertCmd.Transaction = transaction;
                                insertCmd.CommandText = "INSERT INTO LoaiSanPham (MaLoai, TenLoai) VALUES (@ma, @ten);";

                                // thêm parameter 1 lần
                                insertCmd.Parameters.Add(new SqliteParameter("@ma", DbType.String));
                                insertCmd.Parameters.Add(new SqliteParameter("@ten", DbType.String));

                                var cateSeeds = new (string Ma, string Ten)[]
                                {
                                ("L001", "Thời trang"),
                                ("L002", "Báo"),
                                ("L003", "Sách"),
                                ("L004", "Đồ công nghệ")
                                };

                                foreach (var s in cateSeeds)
                                {
                                    insertCmd.Parameters["@ma"].Value = s.Ma;
                                    insertCmd.Parameters["@ten"].Value = s.Ten;
                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    // --- 2) Seed SanPham nếu rỗng ---
                    using (var countCmd = connection.CreateCommand())
                    {
                        countCmd.Transaction = transaction;
                        countCmd.CommandText = "SELECT COUNT(1) FROM SanPham;";
                        long cnt = (long)countCmd.ExecuteScalar();

                        if (cnt == 0)
                        {
                            using (var insertCmd = connection.CreateCommand())
                            {
                                insertCmd.Transaction = transaction;
                                insertCmd.CommandText = @"
                                INSERT INTO SanPham (MaSP, TenSP, DVTinh, DonGia, MaLoai)
                                VALUES (@ma, @ten, @dvt, @gia, @maloai);";

                                insertCmd.Parameters.Add(new SqliteParameter("@ma", DbType.String));
                                insertCmd.Parameters.Add(new SqliteParameter("@ten", DbType.String));
                                insertCmd.Parameters.Add(new SqliteParameter("@dvt", DbType.String));
                                insertCmd.Parameters.Add(new SqliteParameter("@gia", DbType.Int32));
                                insertCmd.Parameters.Add(new SqliteParameter("@maloai", DbType.String));

                                var products = new (string Ma, string Ten, string DVT, int Gia, string ML)[]
                                {
                                ("SP001","Giáo trình Tin học đại cương","quyển",45000,"L003"),
                                ("SP002","Giáo trình C# toàn tập","quyển",70000,"L003"),
                                ("SP003","Thiết kế Web chuyên nghiệp","quyển",30000,"L003"),
                                ("SP004","Áo thun 3 lỗ","cái",50000,"L001"),
                                ("SP005","Quần Jean","cái",200000,"L001"),
                                ("SP006","Giáo trình OOP1","quyển",40000,"L003"),
                                ("SP007","Giáo trình OOP2","quyển",50000,"L003"),
                                ("SP008","Giáo trình Kế toán","quyển",45000,"L003"),
                                ("SP009","Iphone 4s","cái",4500000,"L004"),
                                ("SP010","Iphone 5","cái",8000000,"L004"),
                                ("SP011","Iphone 5s","cái",11000000,"L004"),
                                ("SP012","Máy tính bảng S","cái",7000000,"L004")
                                };

                                foreach (var p in products)
                                {
                                    insertCmd.Parameters["@ma"].Value = p.Ma;
                                    insertCmd.Parameters["@ten"].Value = p.Ten;
                                    insertCmd.Parameters["@dvt"].Value = p.DVT;
                                    insertCmd.Parameters["@gia"].Value = p.Gia;
                                    insertCmd.Parameters["@maloai"].Value = p.ML;
                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    transaction.Commit();
                } // using transaction

                connection.Close();
            } // using connection

        }  
    }
}
