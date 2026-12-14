namespace EditorC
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
            this.rtbCode = new System.Windows.Forms.RichTextBox();
            this.pnlLineNumbers = new System.Windows.Forms.Panel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tsslTrangThai = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbMoi = new System.Windows.Forms.ToolStripButton();
            this.tsbMo = new System.Windows.Forms.ToolStripButton();
            this.tsbLuu = new System.Windows.Forms.ToolStripButton();
            this.tssToolbar = new System.Windows.Forms.ToolStripSeparator();
            this.tsbBienDich = new System.Windows.Forms.ToolStripButton();
            this.tsbThucThi = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBienDichThucThi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTaoMoi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMoFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLuuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tssFile = new System.Windows.Forms.ToolStripSeparator();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBienDich = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThucThi = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlLineNumbers.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rtbCode
            // 
            this.rtbCode.AcceptsTab = true;
            this.rtbCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbCode.Font = new System.Drawing.Font("Cascadia Mono", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.rtbCode.Location = new System.Drawing.Point(60, 52);
            this.rtbCode.Size = new System.Drawing.Size(840, 566);
            this.rtbCode.Text = "";
            this.rtbCode.Name = "rtbCode";
            this.rtbCode.TextChanged += new System.EventHandler(this.rtbCode_TextChanged);
            this.rtbCode.VScroll += new System.EventHandler(this.rtbCode_Refresh);
            this.rtbCode.Resize += new System.EventHandler(this.rtbCode_Refresh);
            this.rtbCode.SelectionChanged += new System.EventHandler(this.rtbCode_Refresh);
            // 
            // pnlLineNumbers
            // 
            this.pnlLineNumbers.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlLineNumbers.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLineNumbers.Location = new System.Drawing.Point(0, 52);
            this.pnlLineNumbers.Size = new System.Drawing.Size(60, 566);
            this.pnlLineNumbers.Name = "pnlLineNumbers";
            this.pnlLineNumbers.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLineNumbers_Paint);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsslTrangThai });
            this.statusStrip1.Location = new System.Drawing.Point(0, 618);
            this.statusStrip1.Size = new System.Drawing.Size(900, 22);
            this.statusStrip1.Name = "statusStrip1";
            // 
            // tsslTrangThai
            // 
            this.tsslTrangThai.ForeColor = System.Drawing.Color.Green;
            this.tsslTrangThai.Text = "Ready";
            this.tsslTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tsslTrangThai.Name = "tsslTrangThai";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsbMoi, this.tsbMo, this.tsbLuu, this.tssToolbar, this.tsbBienDich, this.tsbThucThi });
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Size = new System.Drawing.Size(900, 28);
            this.toolStrip1.Name = "toolStrip1";
            // 
            // tsbMoi
            // 
            this.tsbMoi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMoi.Text = "Mới";
            this.tsbMoi.Name = "tsbMoi";
            this.tsbMoi.Click += new System.EventHandler(this.mnuTaoMoi_Click);
            // 
            // tsbMo
            // 
            this.tsbMo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMo.Text = "Mở";
            this.tsbMo.Name = "tsbMo";
            this.tsbMo.Click += new System.EventHandler(this.mnuMoFile_Click);
            // 
            // tsbLuu
            // 
            this.tsbLuu.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbLuu.Text = "Lưu";
            this.tsbLuu.Name = "tsbLuu";
            this.tsbLuu.Click += new System.EventHandler(this.mnuLuuFile_Click);
            // 
            // tssToolbar
            // 
            this.tssToolbar.Name = "tssToolbar";
            // 
            // tsbBienDich
            // 
            this.tsbBienDich.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbBienDich.Text = "Biên dịch";
            this.tsbBienDich.Name = "tsbBienDich";
            this.tsbBienDich.Click += new System.EventHandler(this.mnuBienDich_Click);
            // 
            // tsbThucThi
            // 
            this.tsbThucThi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbThucThi.Text = "Thực thi";
            this.tsbThucThi.Name = "tsbThucThi";
            this.tsbThucThi.Click += new System.EventHandler(this.mnuThucThi_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuFile, this.mnuBienDichThucThi });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(900, 24);
            this.menuStrip1.Name = "menuStrip1";
            // 
            // mnuFile
            // 
            this.mnuFile.Text = "File";
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuTaoMoi, this.mnuMoFile, this.mnuLuuFile, this.tssFile, this.mnuThoat });
            this.mnuFile.Name = "mnuFile";
            // 
            // mnuBienDichThucThi
            // 
            this.mnuBienDichThucThi.Text = "Biên dịch và thực thi";
            this.mnuBienDichThucThi.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuBienDich, this.mnuThucThi });
            this.mnuBienDichThucThi.Name = "mnuBienDichThucThi";
            // 
            // mnuTaoMoi
            // 
            this.mnuTaoMoi.Text = "Tạo mới";
            this.mnuTaoMoi.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
            this.mnuTaoMoi.Name = "mnuTaoMoi";
            this.mnuTaoMoi.Click += new System.EventHandler(this.mnuTaoMoi_Click);
            // 
            // mnuMoFile
            // 
            this.mnuMoFile.Text = "Mở File";
            this.mnuMoFile.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
            this.mnuMoFile.Name = "mnuMoFile";
            this.mnuMoFile.Click += new System.EventHandler(this.mnuMoFile_Click);
            // 
            // mnuLuuFile
            // 
            this.mnuLuuFile.Text = "Lưu File";
            this.mnuLuuFile.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            this.mnuLuuFile.Name = "mnuLuuFile";
            this.mnuLuuFile.Click += new System.EventHandler(this.mnuLuuFile_Click);
            // 
            // tssFile
            // 
            this.tssFile.Name = "tssFile";
            // 
            // mnuThoat
            // 
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.ShortcutKeyDisplayString = "Alt+F4";
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuBienDich
            // 
            this.mnuBienDich.Text = "Biên dịch";
            this.mnuBienDich.ShortcutKeys = System.Windows.Forms.Keys.F6;
            this.mnuBienDich.Name = "mnuBienDich";
            this.mnuBienDich.Click += new System.EventHandler(this.mnuBienDich_Click);
            // 
            // mnuThucThi
            // 
            this.mnuThucThi.Text = "Thực thi";
            this.mnuThucThi.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.mnuThucThi.Name = "mnuThucThi";
            this.mnuThucThi.Click += new System.EventHandler(this.mnuThucThi_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 640);
            this.MainMenuStrip = this.menuStrip1;
            this.Text = "Bài tập LT Windows";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.rtbCode);
            this.Controls.Add(this.pnlLineNumbers);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.pnlLineNumbers.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.pnlLineNumbers.PerformLayout();
            this.statusStrip1.PerformLayout();
            this.toolStrip1.PerformLayout();
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbCode;
        private System.Windows.Forms.Panel pnlLineNumbers;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsslTrangThai;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbMoi;
        private System.Windows.Forms.ToolStripButton tsbMo;
        private System.Windows.Forms.ToolStripButton tsbLuu;
        private System.Windows.Forms.ToolStripSeparator tssToolbar;
        private System.Windows.Forms.ToolStripButton tsbBienDich;
        private System.Windows.Forms.ToolStripButton tsbThucThi;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuBienDichThucThi;
        private System.Windows.Forms.ToolStripMenuItem mnuTaoMoi;
        private System.Windows.Forms.ToolStripMenuItem mnuMoFile;
        private System.Windows.Forms.ToolStripMenuItem mnuLuuFile;
        private System.Windows.Forms.ToolStripSeparator tssFile;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuBienDich;
        private System.Windows.Forms.ToolStripMenuItem mnuThucThi;
    }
}
