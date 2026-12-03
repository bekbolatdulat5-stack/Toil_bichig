using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace Toil_bichig
{
    public partial class Form1 : Form
    {
        private readonly string _toliConn;
        private readonly string _savedConn;

        private int _selectedId = -1;
        private string _selectedSavedEng = null;

        public Form1()
        {
            InitializeComponent();

            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Toil_bichig");
            Directory.CreateDirectory(dataDir);

            string toliPath = Path.Combine(dataDir, "toli.db");
            string savedPath = Path.Combine(dataDir, "saved.db");

            string sourceToli = Path.Combine(appDir, "toli.db");
            string sourceSaved = Path.Combine(appDir, "saved.db");

            if (!File.Exists(toliPath) && File.Exists(sourceToli))
            {
                File.Copy(sourceToli, toliPath);
            }

            if (!File.Exists(savedPath) && File.Exists(sourceSaved))
            {
                File.Copy(sourceSaved, savedPath);
            }

            _toliConn = $"Data Source={toliPath};Version=3;";
            _savedConn = $"Data Source={savedPath};Version=3;";
        }

        private SQLiteConnection CreateOpenConnection(string connStr)
        {
            var conn = new SQLiteConnection(connStr);
            conn.Open();
            return conn;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Гурван хэлний толь бичиг";

            InitDb();
            InitSavedDb();

            cmbLang.Items.Clear();
            cmbLang.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
            cmbLang.SelectedIndex = 0;

            txtSearch.Text = "Хайх үг...";
            txtSearch.ForeColor = System.Drawing.Color.Gray;

            dataGridView2.CellDoubleClick += dataGridView2_CellDoubleClick;
            dataGridView2.KeyDown += dataGridView2_KeyDown;
            dataGridView2.SelectionChanged += dataGridView2_SelectionChanged;

            LoadData();
            LoadSaved();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            string aboutText =
                "Толь бичиг\n" +
                "Хувилбар: 1.0.0.0\n\n" +
                "Англи – Орос – Монгол толь бичиг.\n\n" +
                "Оюутны код: M.SW24D065\n" +
                "Оюутан: B.Dulat\n" +
                "Copyright © 2026";

            MessageBox.Show(
                aboutText,
                "Програмын тухай",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void Execute(string connStr, string sql, params (string Name, object Value)[] ps)
        {
            using (var conn = CreateOpenConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                foreach (var p in ps)
                {
                    cmd.Parameters.AddWithValue(p.Name, p.Value);
                }
                cmd.ExecuteNonQuery();
            }
        }

        private void InitDb()
        {
            Execute(_toliConn, @"CREATE TABLE IF NOT EXISTS words (
                                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    eng TEXT NOT NULL,
                                    mon TEXT NOT NULL,
                                    rus TEXT NOT NULL)");

            long count;
            using (var conn = CreateOpenConnection(_toliConn))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM words";
                count = Convert.ToInt64(cmd.ExecuteScalar());
            }

            if (count > 0) return;

            string[,] seed =
            {
                { "zero",  "тэг",    "ноль" },
                { "one",   "нэг",    "один" },
                { "two",   "хоёр",   "два" },
                { "three", "гурав",  "три" },
                { "four",  "дөрөв",  "четыре" },
                { "five",  "тав",    "пять" },
                { "six",   "зургаа", "шесть" },
                { "seven", "долоо",  "семь" },
                { "eight", "найм",   "восемь" },
                { "nine",  "ес",     "девять" },
                { "ten",   "арав",   "десять" }
            };

            for (int i = 0; i < seed.GetLength(0); i++)
            {
                Execute(_toliConn,
                    "INSERT INTO words (eng, mon, rus) VALUES (@e, @m, @r)",
                    ("@e", seed[i, 0]), ("@m", seed[i, 1]), ("@r", seed[i, 2]));
            }
        }

        private void InitSavedDb()
        {
            Execute(_savedConn, @"CREATE TABLE IF NOT EXISTS saved_words (
                                    id INTEGER PRIMARY KEY,
                                    eng TEXT NOT NULL,
                                    mon TEXT NOT NULL,
                                    rus TEXT NOT NULL,
                                    saved_at TEXT DEFAULT CURRENT_TIMESTAMP)");
        }

        private void LoadData()
        {
            string searchText = txtSearch.Text;
            if (searchText == "Хайх үг...") searchText = "";

            string q = "%" + searchText.Trim() + "%";
            string where;
            switch (cmbLang.SelectedItem?.ToString())
            {
                case "Англи": where = "eng LIKE @q"; break;
                case "Монгол": where = "mon LIKE @q"; break;
                case "Орос": where = "rus LIKE @q"; break;
                default: where = "eng LIKE @q OR mon LIKE @q OR rus LIKE @q"; break;
            }

            var table = new DataTable();
            using (var conn = CreateOpenConnection(_toliConn))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT id, eng, mon, rus FROM words WHERE " + where + " ORDER BY id";
                cmd.Parameters.AddWithValue("@q", q);
                using (var reader = cmd.ExecuteReader())
                {
                    table.Load(reader);
                }
            }

            dataGridView1.DataSource = table;
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["id"].HeaderText = "№";
                dataGridView1.Columns["eng"].HeaderText = "Англи";
                dataGridView1.Columns["mon"].HeaderText = "Монгол";
                dataGridView1.Columns["rus"].HeaderText = "Орос";
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            UpdateStatusCount(table.Rows.Count);
        }

        private void LoadSaved()
        {
            var table = new DataTable();
            using (var conn = CreateOpenConnection(_savedConn))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT eng, mon, rus FROM saved_words ORDER BY saved_at DESC";
                using (var reader = cmd.ExecuteReader())
                {
                    table.Load(reader);
                }
            }

            dataGridView2.DataSource = table;
            if (dataGridView2.Columns.Count > 0)
            {
                dataGridView2.Columns["eng"].HeaderText = "Англи";
                dataGridView2.Columns["mon"].HeaderText = "Монгол";
                dataGridView2.Columns["rus"].HeaderText = "Орос";
                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void UpdateStatusCount(int wordCount)
        {
            int savedCount = 0;
            using (var conn = CreateOpenConnection(_savedConn))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM saved_words";
                savedCount = Convert.ToInt32(cmd.ExecuteScalar());
            }
            lblCount.Text = "Нийт: " + wordCount + " үг · Санасан: " + savedCount;
        }

        private void ClearInputs()
        {
            dataGridView1.CurrentCell = null;
            txtEng.Clear();
            txtMon.Clear();
            txtRus.Clear();
            _selectedId = -1;
        }

        private bool InputsValid()
        {
            if (string.IsNullOrWhiteSpace(txtEng.Text) ||
                string.IsNullOrWhiteSpace(txtMon.Text) ||
                string.IsNullOrWhiteSpace(txtRus.Text))
            {
                MessageBox.Show("Гурван хэлний үгийг бүгдийг нь бөглөнө үү.");
                return false;
            }
            return true;
        }

        private bool WordExists(string eng, int excludeId = -1)
        {
            using (var conn = CreateOpenConnection(_toliConn))
            using (var cmd = conn.CreateCommand())
            {
                if (excludeId > 0)
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM words WHERE LOWER(eng) = LOWER(@e) AND id != @id";
                    cmd.Parameters.AddWithValue("@e", eng.Trim());
                    cmd.Parameters.AddWithValue("@id", excludeId);
                }
                else
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM words WHERE LOWER(eng) = LOWER(@e)";
                    cmd.Parameters.AddWithValue("@e", eng.Trim());
                }
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private void RemoveSavedWord(string eng)
        {
            if (string.IsNullOrWhiteSpace(eng)) return;

            var confirm = MessageBox.Show(
                $"\"{eng}\" үгийг санасан үгсээс хасах уу?",
                "Санасан үг хасах",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                Execute(_savedConn, "DELETE FROM saved_words WHERE eng = @e", ("@e", eng.Trim()));
                _selectedSavedEng = null;
                LoadSaved();
                LoadData();
            }
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null) return;
            _selectedSavedEng = dataGridView2.CurrentRow.Cells["eng"]?.Value?.ToString();
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string eng = dataGridView2.Rows[e.RowIndex].Cells["eng"]?.Value?.ToString();
            RemoveSavedWord(eng);
        }

        private void dataGridView2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && !string.IsNullOrWhiteSpace(_selectedSavedEng))
            {
                RemoveSavedWord(_selectedSavedEng);
                e.Handled = true;
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Хайх үг...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Хайх үг...";
                txtSearch.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Хайх үг...") return;
            LoadData();
        }

        private void cmbLang_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            var row = dataGridView1.CurrentRow;
            if (row.Cells["id"].Value != null && row.Cells["id"].Value != DBNull.Value)
            {
                _selectedId = Convert.ToInt32(row.Cells["id"].Value);
            }
            txtEng.Text = row.Cells["eng"].Value?.ToString();
            txtMon.Text = row.Cells["mon"].Value?.ToString();
            txtRus.Text = row.Cells["rus"].Value?.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Санах үгээ сонгоно уу.");
                return;
            }

            Execute(_savedConn,
                "INSERT OR IGNORE INTO saved_words (id, eng, mon, rus) VALUES (@id, @e, @m, @r)",
                ("@id", _selectedId), ("@e", txtEng.Text.Trim()),
                ("@m", txtMon.Text.Trim()), ("@r", txtRus.Text.Trim()));
            LoadSaved();
            LoadData();
            MessageBox.Show("Санасан үгэнд хадгалагдлаа.");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!InputsValid()) return;

            if (WordExists(txtEng.Text))
            {
                MessageBox.Show("Энэ англи үг аль хэдийн толь бичигт байна.");
                return;
            }

            Execute(_toliConn,
                "INSERT INTO words (eng, mon, rus) VALUES (@e, @m, @r)",
                ("@e", txtEng.Text.Trim()),
                ("@m", txtMon.Text.Trim()),
                ("@r", txtRus.Text.Trim()));

            ClearInputs();
            LoadData();
            LoadSaved();
            MessageBox.Show("Үг амжилттай нэмэгдлээ.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Засах үгээ хүснэгтээс сонгоно уу.");
                return;
            }
            if (!InputsValid()) return;

            if (WordExists(txtEng.Text, _selectedId))
            {
                MessageBox.Show("Энэ англи үг өөр мөр дээр аль хэдийн бүртгэгдсэн байна.");
                return;
            }

            Execute(_toliConn,
                "UPDATE words SET eng = @e, mon = @m, rus = @r WHERE id = @id",
                ("@e", txtEng.Text.Trim()),
                ("@m", txtMon.Text.Trim()),
                ("@r", txtRus.Text.Trim()),
                ("@id", _selectedId));

            ClearInputs();
            LoadData();
            LoadSaved();
            MessageBox.Show("Үг амжилттай засагдлаа.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0)
            {
                MessageBox.Show("Устгах үгээ хүснэгтээс сонгоно уу.");
                return;
            }

            var confirm = MessageBox.Show(
                "Энэ үгийг устгахдаа итгэлтэй байна уу?",
                "Баталгаажуулалт",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                Execute(_toliConn, "DELETE FROM words WHERE id = @id", ("@id", _selectedId));
                ClearInputs();
                LoadData();
                LoadSaved();
                MessageBox.Show("Үг устгагдлаа.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "Хайх үг...";
            txtSearch.ForeColor = System.Drawing.Color.Gray;
            ClearInputs();
            LoadData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}