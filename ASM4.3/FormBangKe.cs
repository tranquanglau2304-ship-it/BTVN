
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ASM4._3
{
    public partial class FormBangKe : Form
    {
        private decimal soTienGiaoDich;

        private int[] menhGia =
        {
            500000,
            200000,
            100000,
            50000,
            20000,
            10000,
            5000,
            2000,
            1000
        };

        public int[] SoLuongTien { get; private set; }

        public FormBangKe(decimal soTien)
        {
            InitializeComponent();

            soTienGiaoDich = soTien;
            SoLuongTien = new int[menhGia.Length];

            txtSoTienGD.Text = soTienGiaoDich.ToString("N0");

            KhoiTaoBangKe();

            dgvBangKe.CellValueChanged += dgvBangKe_CellValueChanged;
            dgvBangKe.CurrentCellDirtyStateChanged += dgvBangKe_CurrentCellDirtyStateChanged;

            btnLuu.Enabled = false;
            txtTongCong.Text = "0";
        }

        private void KhoiTaoBangKe()
        {
            dgvBangKe.Rows.Clear();

            for (int i = 0; i < menhGia.Length; i++)
            {
                int row = dgvBangKe.Rows.Add(
                    menhGia[i].ToString("N0"),
                    "",
                    "0"
                );

                dgvBangKe.Rows[row].Cells["colMenhGia"].Value = menhGia[i];
                dgvBangKe.Rows[row].Cells["colThanhTien"].Value = 0;
            }
        }

        private void dgvBangKe_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvBangKe.IsCurrentCellDirty)
            {
                dgvBangKe.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvBangKe_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvBangKe.Columns[e.ColumnIndex].Name == "colSoLuong")
            {
                TinhTongCong();
            }
        }

        private void TinhTongCong()
        {
            decimal tong = 0;

            for (int i = 0; i < dgvBangKe.Rows.Count; i++)
            {
                int menhGiaTien = Convert.ToInt32(
                    dgvBangKe.Rows[i].Cells["colMenhGia"].Value
                );

                int soLuong = 0;

                object giaTri = dgvBangKe.Rows[i].Cells["colSoLuong"].Value;

                if (giaTri != null && giaTri.ToString() != "")
                {
                    if (!int.TryParse(giaTri.ToString(), out soLuong) || soLuong < 0)
                    {
                        MessageBox.Show("Số lượng phải là số nguyên không âm!");
                        dgvBangKe.Rows[i].Cells["colSoLuong"].Value = "";
                        return;
                    }
                }

                decimal thanhTien = menhGiaTien * soLuong;

                dgvBangKe.Rows[i].Cells["colThanhTien"].Value =
                    thanhTien.ToString("N0");

                tong += thanhTien;
            }

            txtTongCong.Text = tong.ToString("N0");

            if (tong > soTienGiaoDich)
            {
                txtTongCong.ForeColor = Color.Red;
                btnLuu.Enabled = false;
            }
            else if (tong < soTienGiaoDich)
            {
                txtTongCong.ForeColor = Color.Blue;
                btnLuu.Enabled = false;
            }
            else
            {
                txtTongCong.ForeColor = Color.Green;
                btnLuu.Enabled = true;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < menhGia.Length; i++)
            {
                int soLuong = 0;

                object giaTri = dgvBangKe.Rows[i].Cells["colSoLuong"].Value;

                if (giaTri != null)
                    int.TryParse(giaTri.ToString(), out soLuong);

                SoLuongTien[i] = soLuong;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
