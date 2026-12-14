
namespace ASM4._3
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
            label1 = new Label();
            txtSoTien = new TextBox();
            label2 = new Label();
            txtMGD = new TextBox();
            cboHinhThuc = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            txtGhiChu = new TextBox();
            label5 = new Label();
            label6 = new Label();
            dgvGiaoDich = new DataGridView();
            colSTT = new DataGridViewTextBoxColumn();
            colMGD = new DataGridViewTextBoxColumn();
            colHinhThuc = new DataGridViewTextBoxColumn();
            colSoTien = new DataGridViewTextBoxColumn();
            colGhiChu = new DataGridViewTextBoxColumn();
            label7 = new Label();
            txtSoDu = new TextBox();
            btnThem = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 47);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 0;
            label1.Text = "Hình thức:";
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(159, 164);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(143, 27);
            txtSoTien.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 109);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 2;
            label2.Text = "MGD:";
            // 
            // txtMGD
            // 
            txtMGD.Location = new Point(159, 106);
            txtMGD.Name = "txtMGD";
            txtMGD.Size = new Size(190, 27);
            txtMGD.TabIndex = 3;
            // 
            // cboHinhThuc
            // 
            cboHinhThuc.FormattingEnabled = true;
            cboHinhThuc.Location = new Point(159, 39);
            cboHinhThuc.Name = "cboHinhThuc";
            cboHinhThuc.Size = new Size(190, 28);
            cboHinhThuc.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(68, 167);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 5;
            label3.Text = "Số tiền:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(68, 226);
            label4.Name = "label4";
            label4.Size = new Size(61, 20);
            label4.TabIndex = 6;
            label4.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(159, 226);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(237, 125);
            txtGhiChu.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 9);
            label5.Name = "label5";
            label5.Size = new Size(70, 20);
            label5.TabIndex = 8;
            label5.Text = "Thống kê";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(468, 9);
            label6.Name = "label6";
            label6.Size = new Size(193, 20);
            label6.TabIndex = 9;
            label6.Text = "Quản lý dòng tiền giao dịch";
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Columns.AddRange(new DataGridViewColumn[] { colSTT, colMGD, colHinhThuc, colSoTien, colGhiChu });
            dgvGiaoDich.Location = new Point(443, 39);
            dgvGiaoDich.MultiSelect = false;
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.RowHeadersWidth = 51;
            dgvGiaoDich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoDich.Size = new Size(493, 279);
            dgvGiaoDich.TabIndex = 10;
            // 
            // colSTT
            // 
            colSTT.HeaderText = "STT";
            colSTT.MinimumWidth = 6;
            colSTT.Name = "colSTT";
            colSTT.ReadOnly = true;
            // 
            // colMGD
            // 
            colMGD.HeaderText = "MGD";
            colMGD.MinimumWidth = 6;
            colMGD.Name = "colMGD";
            colMGD.ReadOnly = true;
            // 
            // colHinhThuc
            // 
            colHinhThuc.HeaderText = "Hình thức";
            colHinhThuc.MinimumWidth = 6;
            colHinhThuc.Name = "colHinhThuc";
            colHinhThuc.ReadOnly = true;
            // 
            // colSoTien
            // 
            colSoTien.HeaderText = "Số tiền";
            colSoTien.MinimumWidth = 6;
            colSoTien.Name = "colSoTien";
            colSoTien.ReadOnly = true;
            // 
            // colGhiChu
            // 
            colGhiChu.HeaderText = "Ghi chú";
            colGhiChu.MinimumWidth = 6;
            colGhiChu.Name = "colGhiChu";
            colGhiChu.ReadOnly = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(613, 331);
            label7.Name = "label7";
            label7.Size = new Size(48, 20);
            label7.TabIndex = 11;
            label7.Text = "Số dư";
            // 
            // txtSoDu
            // 
            txtSoDu.Location = new Point(667, 324);
            txtSoDu.Name = "txtSoDu";
            txtSoDu.ReadOnly = true;
            txtSoDu.Size = new Size(176, 27);
            txtSoDu.TabIndex = 12;
            txtSoDu.TextAlign = HorizontalAlignment.Right;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(159, 377);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(108, 56);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(948, 499);
            Controls.Add(btnThem);
            Controls.Add(txtSoDu);
            Controls.Add(label7);
            Controls.Add(dgvGiaoDich);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtGhiChu);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cboHinhThuc);
            Controls.Add(txtMGD);
            Controls.Add(label2);
            Controls.Add(txtSoTien);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Quản lý dòng tiền";
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSoTien;
        private Label label2;
        private TextBox txtMGD;
        private ComboBox cboHinhThuc;
        private Label label3;
        private Label label4;
        private TextBox txtGhiChu;
        private Label label5;
        private Label label6;
        private DataGridView dgvGiaoDich;
        private Label label7;
        private TextBox txtSoDu;
        private DataGridViewTextBoxColumn colSTT;
        private DataGridViewTextBoxColumn colMGD;
        private DataGridViewTextBoxColumn colHinhThuc;
        private DataGridViewTextBoxColumn colSoTien;
        private DataGridViewTextBoxColumn colGhiChu;
        private Button btnThem;
    }
}
