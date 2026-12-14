
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace ASM4._3
{
    public partial class Form1 : Form
    {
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

        // Lưu số lượng tiền hiện có theo từng mệnh giá
        private Dictionary<int, int> soLuongTien =
            new Dictionary<int, int>();

        private int soThuTu = 0;

        public Form1()
        {
            InitializeComponent();

            // Khởi tạo số lượng tiền ban đầu
            foreach (int mg in menhGia)
            {
                soLuongTien[mg] = 0;
            }

            // Khởi tạo ComboBox
            cboHinhThuc.Items.Clear();
            cboHinhThuc.Items.Add("Nộp tiền");
            cboHinhThuc.Items.Add("Rút tiền");
            cboHinhThuc.SelectedIndex = 0;

            // Khởi tạo số dư
            txtSoDu.Text = "0";

            // Gắn sự kiện nút Thêm
            btnThem.Click += btnThem_Click;
        }

        // Tính số dư hiện tại
        private decimal TinhSoDu()
        {
            decimal tong = 0;

            foreach (var item in soLuongTien)
            {
                tong += (decimal)item.Key * item.Value;
            }

            return tong;
        }

        // Xử lý nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            string mgd = txtMGD.Text.Trim();
            string hinhThuc = cboHinhThuc.Text;
            string ghiChu = txtGhiChu.Text.Trim();

            // Kiểm tra MGD
            if (mgd == "")
            {
                MessageBox.Show("Vui lòng nhập mã giao dịch!");
                txtMGD.Focus();
                return;
            }

            // Kiểm tra hình thức
            if (hinhThuc == "")
            {
                MessageBox.Show("Vui lòng chọn hình thức giao dịch!");
                return;
            }

            // Kiểm tra số tiền
            string chuoiTien = txtSoTien.Text.Trim()
                .Replace(",", "")
                .Replace(".", "")
                .Replace(" ", "");

            decimal soTien;

            if (!decimal.TryParse(
                chuoiTien,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out soTien) || soTien <= 0)
            {
                MessageBox.Show("Số tiền không hợp lệ!");
                txtSoTien.Focus();
                return;
            }

            // Số tiền phải chia hết cho 1000
            if (soTien % 1000 != 0)
            {
                MessageBox.Show("Số tiền phải là bội số của 1.000 VND!");
                return;
            }

            // Kiểm tra số dư khi rút tiền
            if (hinhThuc == "Rút tiền" && soTien > TinhSoDu())
            {
                MessageBox.Show("Số dư không đủ để thực hiện giao dịch!");
                return;
            }

            // Mở Form bảng kê
            using (FormBangKe form = new FormBangKe(soTien))
            {
                DialogResult ketQua = form.ShowDialog();

                if (ketQua != DialogResult.OK)
                    return;

                // Kiểm tra số lượng tiền trong bảng kê
                int[] soLuong = form.SoLuongTien;

                for (int i = 0; i < menhGia.Length; i++)
                {
                    if (soLuong[i] < 0)
                    {
                        MessageBox.Show("Số lượng tiền không hợp lệ!");
                        return;
                    }

                    // Khi rút tiền, không được vượt số tiền đang có
                    if (hinhThuc == "Rút tiền" &&
                        soLuong[i] > soLuongTien[menhGia[i]])
                    {
                        MessageBox.Show(
                            "Không đủ tiền mệnh giá " +
                            menhGia[i].ToString("N0") +
                            " VND để thực hiện giao dịch!");

                        return;
                    }
                }

                // Cập nhật số lượng tiền theo hình thức giao dịch
                for (int i = 0; i < menhGia.Length; i++)
                {
                    if (hinhThuc == "Nộp tiền")
                    {
                        soLuongTien[menhGia[i]] += soLuong[i];
                    }
                    else
                    {
                        soLuongTien[menhGia[i]] -= soLuong[i];
                    }
                }
            }

            // Thêm giao dịch vào DataGridView
            soThuTu++;

            dgvGiaoDich.Rows.Add(
                soThuTu,
                mgd,
                hinhThuc,
                soTien.ToString("N0"),
                ghiChu
            );

            // Cập nhật số dư
            txtSoDu.Text = TinhSoDu().ToString("N0");

            // Thông báo thành công
            MessageBox.Show(
                "Thêm giao dịch thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Xóa dữ liệu nhập
            txtMGD.Clear();
            txtSoTien.Clear();
            txtGhiChu.Clear();

            txtMGD.Focus();
        }
    }
}
