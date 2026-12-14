namespace ASM4._3
{
    partial class FormBangKe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtSoTienGD = new TextBox();
            dgvBangKe = new DataGridView();
            colMenhGia = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            btnLuu = new Button();
            label3 = new Label();
            txtTongCong = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvBangKe).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(297, 19);
            label1.Name = "label1";
            label1.Size = new Size(146, 20);
            label1.TabIndex = 0;
            label1.Text = "Bảng kê các loại tiền";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(201, 63);
            label2.Name = "label2";
            label2.Size = new Size(94, 20);
            label2.TabIndex = 1;
            label2.Text = "Tổng số tiền:";
            // 
            // txtSoTienGD
            // 
            txtSoTienGD.Location = new Point(301, 56);
            txtSoTienGD.Name = "txtSoTienGD";
            txtSoTienGD.Size = new Size(200, 27);
            txtSoTienGD.TabIndex = 2;
            txtSoTienGD.Text = "0";
            txtSoTienGD.TextAlign = HorizontalAlignment.Right;
            // 
            // dgvBangKe
            // 
            dgvBangKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangKe.Columns.AddRange(new DataGridViewColumn[] { colMenhGia, colSoLuong, colThanhTien });
            dgvBangKe.Location = new Point(184, 89);
            dgvBangKe.Name = "dgvBangKe";
            dgvBangKe.RowHeadersWidth = 51;
            dgvBangKe.Size = new Size(431, 271);
            dgvBangKe.TabIndex = 3;
            // 
            // colMenhGia
            // 
            colMenhGia.HeaderText = "Mệnh giá";
            colMenhGia.MinimumWidth = 6;
            colMenhGia.Name = "colMenhGia";
            colMenhGia.ReadOnly = true;
            colMenhGia.Width = 125;
            // 
            // colSoLuong
            // 
            colSoLuong.HeaderText = "Số lượng";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.Width = 125;
            // 
            // colThanhTien
            // 
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            colThanhTien.Width = 125;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(184, 376);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(140, 55);
            btnLuu.TabIndex = 4;
            btnLuu.Text = "Lưu / Cập nhật";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(384, 393);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 5;
            label3.Text = "Tổng cộng:";
            // 
            // txtTongCong
            // 
            txtTongCong.Location = new Point(473, 386);
            txtTongCong.Name = "txtTongCong";
            txtTongCong.Size = new Size(125, 27);
            txtTongCong.TabIndex = 6;
            txtTongCong.Text = "0";
            txtTongCong.TextAlign = HorizontalAlignment.Right;
            // 
            // FormBangKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 467);
            Controls.Add(txtTongCong);
            Controls.Add(label3);
            Controls.Add(btnLuu);
            Controls.Add(dgvBangKe);
            Controls.Add(txtSoTienGD);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormBangKe";
            Text = "Bảng kê các loại tiền";
            ((System.ComponentModel.ISupportInitialize)dgvBangKe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtSoTienGD;
        private DataGridView dgvBangKe;
        private Button btnLuu;
        private Label label3;
        private TextBox txtTongCong;
        private DataGridViewTextBoxColumn colMenhGia;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colThanhTien;
    }
}