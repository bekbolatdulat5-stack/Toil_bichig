using System.Drawing;
using System.Windows.Forms;

namespace Toil_bichig
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTop = new Panel();
            cmbLang = new ComboBox();
            lblLang = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            panelBottom = new Panel();
            btnAbout = new Button();
            btnSave = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtRus = new TextBox();
            lblRus = new Label();
            txtMon = new TextBox();
            lblMon = new Label();
            txtEng = new TextBox();
            lblEng = new Label();
            statusStrip1 = new StatusStrip();
            lblCount = new ToolStripStatusLabel();
            dataGridView1 = new DataGridView();
            dataGridView2 = new DataGridView();
            panelTop.SuspendLayout();
            panelBottom.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();

            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(241, 245, 249);
            panelTop.Controls.Add(cmbLang);
            panelTop.Controls.Add(lblLang);
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(lblSearch);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(3, 4, 3, 4);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1010, 72);
            panelTop.TabIndex = 0;

            // 
            // cmbLang
            // 
            cmbLang.BackColor = Color.White;
            cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLang.FlatStyle = FlatStyle.Flat;
            cmbLang.Font = new Font("Segoe UI", 10F);
            cmbLang.FormattingEnabled = true;
            cmbLang.Location = new Point(876, 19);
            cmbLang.Margin = new Padding(3, 4, 3, 4);
            cmbLang.Name = "cmbLang";
            cmbLang.Size = new Size(118, 28);
            cmbLang.TabIndex = 3;
            cmbLang.SelectedIndexChanged += cmbLang_SelectedIndexChanged;

            // 
            // lblLang
            // 
            lblLang.AutoSize = true;
            lblLang.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblLang.ForeColor = Color.FromArgb(51, 65, 85);
            lblLang.Location = new Point(828, 23);
            lblLang.Name = "lblLang";
            lblLang.Size = new Size(42, 20);
            lblLang.TabIndex = 2;
            lblLang.Text = "Хэл:";

            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.Gray;
            txtSearch.Location = new Point(74, 20);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(310, 27);
            txtSearch.TabIndex = 1;
            txtSearch.Text = "Хайх үг...";
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.Enter += txtSearch_Enter;
            txtSearch.Leave += txtSearch_Leave;

            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(51, 65, 85);
            lblSearch.Location = new Point(16, 23);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(51, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Хайх:";

            // 
            // panelBottom
            // 
            panelBottom.BackColor = Color.FromArgb(241, 245, 249);
            panelBottom.Controls.Add(btnAbout);
            panelBottom.Controls.Add(btnSave);
            panelBottom.Controls.Add(btnClear);
            panelBottom.Controls.Add(btnDelete);
            panelBottom.Controls.Add(btnUpdate);
            panelBottom.Controls.Add(btnAdd);
            panelBottom.Controls.Add(txtRus);
            panelBottom.Controls.Add(lblRus);
            panelBottom.Controls.Add(txtMon);
            panelBottom.Controls.Add(lblMon);
            panelBottom.Controls.Add(txtEng);
            panelBottom.Controls.Add(lblEng);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 526);
            panelBottom.Margin = new Padding(3, 4, 3, 4);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1010, 144);
            panelBottom.TabIndex = 1;

            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(22, 163, 74);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(142, 76);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(122, 44);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "+ Нэмэх";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.White;
            btnUpdate.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F);
            btnUpdate.ForeColor = Color.FromArgb(30, 41, 59);
            btnUpdate.Location = new Point(278, 76);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(122, 44);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "✏ Засах";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(254, 242, 242);
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F);
            btnDelete.ForeColor = Color.FromArgb(185, 28, 28);
            btnDelete.Location = new Point(414, 76);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(122, 44);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "🗑 Устгах";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.5F);
            btnClear.ForeColor = Color.FromArgb(30, 41, 59);
            btnClear.Location = new Point(550, 76);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(124, 44);
            btnClear.TabIndex = 9;
            btnClear.Text = "🔄 Цэвэрлэх";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;

            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(688, 76);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(122, 44);
            btnSave.TabIndex = 10;
            btnSave.Text = "🌿 Санах";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // 
            // btnAbout
            // 
            btnAbout.BackColor = Color.White;
            btnAbout.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.Font = new Font("Segoe UI", 9.5F);
            btnAbout.ForeColor = Color.FromArgb(30, 41, 59);
            btnAbout.Location = new Point(824, 76);
            btnAbout.Margin = new Padding(3, 4, 3, 4);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(122, 44);
            btnAbout.TabIndex = 11;
            btnAbout.Text = "Тухай";
            btnAbout.UseVisualStyleBackColor = false;
            btnAbout.Click += btnAbout_Click;

            // 
            // txtRus
            // 
            txtRus.BackColor = Color.White;
            txtRus.BorderStyle = BorderStyle.FixedSingle;
            txtRus.Font = new Font("Segoe UI", 10F);
            txtRus.Location = new Point(712, 20);
            txtRus.Margin = new Padding(3, 4, 3, 4);
            txtRus.Name = "txtRus";
            txtRus.Size = new Size(282, 27);
            txtRus.TabIndex = 5;

            // 
            // lblRus
            // 
            lblRus.AutoSize = true;
            lblRus.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblRus.ForeColor = Color.FromArgb(51, 65, 85);
            lblRus.Location = new Point(662, 23);
            lblRus.Name = "lblRus";
            lblRus.Size = new Size(44, 20);
            lblRus.TabIndex = 4;
            lblRus.Text = "Орос";

            // 
            // txtMon
            // 
            txtMon.BackColor = Color.White;
            txtMon.BorderStyle = BorderStyle.FixedSingle;
            txtMon.Font = new Font("Segoe UI", 10F);
            txtMon.Location = new Point(442, 20);
            txtMon.Margin = new Padding(3, 4, 3, 4);
            txtMon.Name = "txtMon";
            txtMon.Size = new Size(202, 27);
            txtMon.TabIndex = 3;

            // 
            // lblMon
            // 
            lblMon.AutoSize = true;
            lblMon.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblMon.ForeColor = Color.FromArgb(51, 65, 85);
            lblMon.Location = new Point(368, 23);
            lblMon.Name = "lblMon";
            lblMon.Size = new Size(67, 20);
            lblMon.TabIndex = 2;
            lblMon.Text = "Монгол";

            // 
            // txtEng
            // 
            txtEng.BackColor = Color.White;
            txtEng.BorderStyle = BorderStyle.FixedSingle;
            txtEng.Font = new Font("Segoe UI", 10F);
            txtEng.Location = new Point(74, 20);
            txtEng.Margin = new Padding(3, 4, 3, 4);
            txtEng.Name = "txtEng";
            txtEng.Size = new Size(276, 27);
            txtEng.TabIndex = 1;

            // 
            // lblEng
            // 
            lblEng.AutoSize = true;
            lblEng.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblEng.ForeColor = Color.FromArgb(51, 65, 85);
            lblEng.Location = new Point(16, 23);
            lblEng.Name = "lblEng";
            lblEng.Size = new Size(53, 20);
            lblEng.TabIndex = 0;
            lblEng.Text = "Англи";

            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.FromArgb(226, 232, 240);
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblCount });
            statusStrip1.Location = new Point(0, 670);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(6, 2, 16, 2);
            statusStrip1.Size = new Size(1010, 26);
            statusStrip1.TabIndex = 2;

            // 
            // lblCount
            // 
            lblCount.Font = new Font("Segoe UI", 9F);
            lblCount.ForeColor = Color.FromArgb(30, 41, 59);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(168, 20);
            lblCount.Text = "Нийт: 10 үг · Санасан: 0";

            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252)
            };
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Padding = new Padding(6)
            };
            dataGridView1.ColumnHeadersHeight = 36;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                SelectionBackColor = Color.FromArgb(37, 99, 235),
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                Padding = new Padding(6, 3, 6, 3)
            };
            dataGridView1.Dock = DockStyle.Left;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(226, 232, 240);
            dataGridView1.Location = new Point(0, 72);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(669, 454);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;

            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(240, 253, 244)
            };
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.BackgroundColor = Color.FromArgb(248, 250, 252);
            dataGridView2.BorderStyle = BorderStyle.None;
            dataGridView2.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView2.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView2.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(22, 101, 52),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Padding = new Padding(6)
            };
            dataGridView2.ColumnHeadersHeight = 36;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView2.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                SelectionBackColor = Color.FromArgb(22, 163, 74),
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                Padding = new Padding(6, 3, 6, 3)
            };
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.EnableHeadersVisualStyles = false;
            dataGridView2.GridColor = Color.FromArgb(226, 232, 240);
            dataGridView2.Location = new Point(669, 72);
            dataGridView2.Margin = new Padding(3, 4, 3, 4);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.RowTemplate.Height = 30;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(341, 454);
            dataGridView2.TabIndex = 4;

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1010, 696);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Controls.Add(statusStrip1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Гурван хэлний толь бичиг";
            Load += Form1_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTop;
        private ComboBox cmbLang;
        private Label lblLang;
        private TextBox txtSearch;
        private Label lblSearch;
        private Panel panelBottom;
        private Button btnAbout;
        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private TextBox txtRus;
        private Label lblRus;
        private TextBox txtMon;
        private Label lblMon;
        private TextBox txtEng;
        private Label lblEng;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblCount;
        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn NUmber;
        private DataGridViewTextBoxColumn Англи;
        private DataGridViewTextBoxColumn Монгол;
        private DataGridViewTextBoxColumn Орос;
    }
}