using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace EditorC
{
    public partial class Form1 : Form
    {
        // ====== Win32: tắt vẽ lại + giữ vị trí cuộn khi tô màu cú pháp ======
        private const int WM_SETREDRAW = 0x000B;
        private const int EM_GETSCROLLPOS = 0x0400 + 221;
        private const int EM_SETSCROLLPOS = 0x0400 + 222;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref Point lParam);

        // ====== Cấu hình ======
        private const string TIEU_DE = "Bài tập LT Windows";
        private const string LOC_FILE = "CPP Files (*.cpp)|*.cpp|C Files (*.c)|*.c|All Files (*.*)|*.*";
        private const int SO_DONG_TOI_DA_STATUS = 8;     // giới hạn số dòng hiện trên StatusStrip
        private const int THOI_GIAN_CHAY_TOI_DA_MS = 5000;

        private static readonly Color MAU_XANH = Color.Green;
        private static readonly Color MAU_DO = Color.Red;

        // Từ khóa C/C++ (tô Blue), chuỗi (Brown), chú thích (Green)
        private static readonly Regex SyntaxRegex = new Regex(
            @"(?<comment>//[^\n]*|/\*.*?(\*/|\z))" +
            @"|(?<string>""(\\.|[^""\\\n])*""?)" +
            @"|(?<char>'(\\.|[^'\\\n])*'?)" +
            @"|(?<pre>^[ \t]*#[ \t]*\w+)" +
            @"|(?<kw>\b(auto|bool|break|case|catch|char|class|const|continue|default|delete|do|double|else|enum|extern|false|float|for|goto|if|include|inline|int|long|main|namespace|new|nullptr|private|protected|public|register|return|short|signed|sizeof|static|struct|switch|template|this|throw|true|try|typedef|union|unsigned|using|void|volatile|while)\b)",
            RegexOptions.Singleline | RegexOptions.Multiline | RegexOptions.Compiled);

        // ====== Trạng thái ======
        private string _filePath = null;      // null = chưa lưu
        private bool _modified = false;
        private bool _loading = false;
        private bool _highlighting = false;
        private bool _busy = false;

        public Form1()
        {
            InitializeComponent();

            // Panel đánh số dòng: bật double buffer để không nhấp nháy
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(pnlLineNumbers, true);

            // Cho phép đọc output của chương trình theo code page của Windows (OEM)
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Mẫu code ban đầu
            NapNoiDung("#include <stdio.h>\n\nint main()\n{\n    // chu thich 1 dong\n    printf(\"Hello World\\n\");\n    return 0;\n}\n");
            _filePath = null;
            _modified = false;
            CapNhatTieuDe();
            SetStatus("Ready", MAU_XANH);
        }

        // =====================================================================
        //  TIÊU ĐỀ + TRẠNG THÁI
        // =====================================================================
        private void CapNhatTieuDe()
        {
            string ten = _filePath == null ? "Untitled" : Path.GetFileName(_filePath);
            Text = $"{TIEU_DE} - {ten}{(_modified ? "*" : "")}";
        }

        // Hiện thông tin lên StatusStrip (cắt bớt nếu quá dài)
        private void SetStatus(string noiDung, Color mau)
        {
            noiDung = noiDung.Replace("\r\n", "\n").Trim('\n', ' ', '\t');
            string[] dong = noiDung.Split('\n');
            string hienThi = dong.Length > SO_DONG_TOI_DA_STATUS
                ? string.Join("\n", dong.Take(SO_DONG_TOI_DA_STATUS)) + "\n..."
                : noiDung;

            tsslTrangThai.ForeColor = mau;
            tsslTrangThai.Text = hienThi;
            tsslTrangThai.ToolTipText = noiDung;     // rê chuột để xem đầy đủ
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            menuStrip1.Enabled = !busy;
            toolStrip1.Enabled = !busy;
        }

        // =====================================================================
        //  NẠP / TÔ MÀU / ĐÁNH SỐ DÒNG
        // =====================================================================
        private void NapNoiDung(string noiDung)
        {
            _loading = true;
            rtbCode.Text = noiDung.Replace("\r\n", "\n");
            _loading = false;
            TaoMauCuPhap();
            pnlLineNumbers.Invalidate();
        }

        private void rtbCode_TextChanged(object sender, EventArgs e)
        {
            if (_loading || _highlighting) return;

            if (!_modified)
            {
                _modified = true;
                CapNhatTieuDe();
            }
            TaoMauCuPhap();
            pnlLineNumbers.Invalidate();
        }

        private void rtbCode_Refresh(object sender, EventArgs e)
        {
            pnlLineNumbers.Invalidate();
        }

        // Tô màu cú pháp: toàn bộ văn bản (tắt vẽ lại, giữ con trỏ + vị trí cuộn)
        private void TaoMauCuPhap()
        {
            if (_highlighting) return;
            _highlighting = true;

            IntPtr h = rtbCode.Handle;
            int selStart = rtbCode.SelectionStart;
            int selLen = rtbCode.SelectionLength;
            Point scroll = Point.Empty;
            SendMessage(h, EM_GETSCROLLPOS, IntPtr.Zero, ref scroll);
            SendMessage(h, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);

            try
            {
                string text = rtbCode.Text;

                rtbCode.SelectAll();
                rtbCode.SelectionColor = Color.Black;

                foreach (Match m in SyntaxRegex.Matches(text))
                {
                    Color mau;
                    if (m.Groups["comment"].Success) mau = Color.Green;
                    else if (m.Groups["string"].Success || m.Groups["char"].Success) mau = Color.Brown;
                    else mau = Color.Blue;                       // từ khóa + #include

                    rtbCode.Select(m.Index, m.Length);
                    rtbCode.SelectionColor = mau;
                }
            }
            finally
            {
                rtbCode.Select(selStart, selLen);
                SendMessage(h, EM_SETSCROLLPOS, IntPtr.Zero, ref scroll);
                SendMessage(h, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);
                rtbCode.Invalidate();
                _highlighting = false;
            }
        }

        // Vẽ số dòng (đánh số theo dòng logic, giống Dev-C++)
        private void pnlLineNumbers_Paint(object sender, PaintEventArgs e)
        {
            string text = rtbCode.Text;
            int chieuCao = pnlLineNumbers.ClientSize.Height;
            int lineHeight = rtbCode.Font.Height;

            // Dòng đầu tiên đang nhìn thấy
            int kyTuDau = rtbCode.GetCharIndexFromPosition(new Point(0, 0));
            int dauDong = kyTuDau <= 0 ? 0 : text.LastIndexOf('\n', kyTuDau - 1) + 1;
            int soDong = 1 + text.AsSpan(0, dauDong).Count('\n');

            int idx = dauDong;
            while (true)
            {
                Point p = rtbCode.GetPositionFromCharIndex(idx);
                if (p.Y > chieuCao) break;

                TextRenderer.DrawText(
                    e.Graphics, soDong.ToString(), rtbCode.Font,
                    new Rectangle(0, p.Y, pnlLineNumbers.Width - 6, lineHeight),
                    Color.DimGray,
                    TextFormatFlags.Right | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

                int tiep = text.IndexOf('\n', idx);
                if (tiep < 0) break;
                idx = tiep + 1;
                soDong++;
            }
        }

        // =====================================================================
        //  MENU FILE: TẠO MỚI / MỞ / LƯU / THOÁT
        // =====================================================================
        // Hỏi lưu nếu nội dung đã thay đổi. Trả về false nếu người dùng bấm Cancel.
        private bool HoiLuuNeuCanThiet()
        {
            if (!_modified) return true;

            var kq = MessageBox.Show(
                "Nội dung đã thay đổi. Bạn có muốn lưu lại không?",
                TIEU_DE, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (kq == DialogResult.Cancel) return false;
            if (kq == DialogResult.Yes) return LuuFile(false);
            return true;
        }

        private void mnuTaoMoi_Click(object sender, EventArgs e)
        {
            if (_busy || !HoiLuuNeuCanThiet()) return;

            NapNoiDung("");
            _filePath = null;
            _modified = false;
            CapNhatTieuDe();
            SetStatus("Ready", MAU_XANH);
            rtbCode.Focus();
        }

        private void mnuMoFile_Click(object sender, EventArgs e)
        {
            if (_busy || !HoiLuuNeuCanThiet()) return;

            using var dlg = new OpenFileDialog
            {
                Title = "Mở file",
                Filter = LOC_FILE,
                FilterIndex = 1
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                NapNoiDung(File.ReadAllText(dlg.FileName));
                _filePath = dlg.FileName;
                _modified = false;
                CapNhatTieuDe();
                SetStatus("Ready", MAU_XANH);
                rtbCode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được file:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuLuuFile_Click(object sender, EventArgs e)
        {
            if (_busy) return;
            LuuFile(false);
        }

        // Lưu file. hoiViTri = true -> luôn hiện hộp thoại (Save As)
        private bool LuuFile(bool hoiViTri)
        {
            if (_filePath == null || hoiViTri)
            {
                using var dlg = new SaveFileDialog
                {
                    Title = "Lưu file",
                    Filter = LOC_FILE,
                    FilterIndex = 1,
                    DefaultExt = "cpp",
                    AddExtension = true,
                    FileName = _filePath == null ? "untitled.cpp" : Path.GetFileName(_filePath)
                };
                if (dlg.ShowDialog(this) != DialogResult.OK) return false;
                _filePath = dlg.FileName;
            }

            try
            {
                File.WriteAllText(_filePath, rtbCode.Text.Replace("\n", "\r\n"), new UTF8Encoding(false));
                _modified = false;
                CapNhatTieuDe();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được file:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!HoiLuuNeuCanThiet()) e.Cancel = true;
        }

        // =====================================================================
        //  BIÊN DỊCH (F6) / THỰC THI (F5)
        // =====================================================================
        private async void mnuBienDich_Click(object sender, EventArgs e)
        {
            await BienDichVaChay(false);
        }

        private async void mnuThucThi_Click(object sender, EventArgs e)
        {
            await BienDichVaChay(true);
        }

        private async Task BienDichVaChay(bool chay)
        {
            if (_busy) return;

            // 1. File chưa lưu -> mở hộp thoại lưu (đã có đường dẫn mà có sửa -> tự lưu)
            if (_filePath == null || _modified)
            {
                if (!LuuFile(false))
                {
                    SetStatus("Cần lưu file trước khi biên dịch.", MAU_DO);
                    return;
                }
            }

            // 2. Tìm gcc.exe / g++.exe
            string thuMucGcc = TimThuMucGcc();
            if (thuMucGcc == null)
            {
                SetStatus("Không tìm thấy gcc.exe. Hãy cài MinGW (hoặc Dev-C++) rồi thử lại.", MAU_DO);
                return;
            }
            bool laFileC = string.Equals(Path.GetExtension(_filePath), ".c", StringComparison.OrdinalIgnoreCase);
            string gcc = ChonTrinhBienDich(thuMucGcc, laFileC);

            string nguon = _filePath;
            string exe = Path.ChangeExtension(nguon, ".exe");
            string thuMucLamViec = Path.GetDirectoryName(nguon);

            SetBusy(true);
            SetStatus("Đang biên dịch...", Color.DimGray);

            try
            {
                // 3. Biên dịch
                var bd = await Task.Run(() => ChayTienTrinh(
                    gcc, new[] { nguon, "-o", exe }, thuMucLamViec, thuMucGcc, 60000,
                    Encoding.UTF8, false));

                if (bd.ExitCode != 0 || bd.TimedOut)
                {
                    string loi = (bd.Stderr + bd.Stdout).Trim();
                    if (bd.TimedOut) loi = "Biên dịch quá lâu, đã dừng.\n" + loi;
                    SetStatus(loi.Length > 0 ? loi : "Biên dịch thất bại.", MAU_DO);
                    return;
                }

                if (!chay)
                {
                    SetStatus("Compilation succeeded.", MAU_XANH);
                    return;
                }

                // 4. Thực thi, lấy kết quả hiện lên StatusStrip
                SetStatus("Đang thực thi...", Color.DimGray);
                Encoding mh = LayEncodingConsole();
                var kq = await Task.Run(() => ChayTienTrinh(
                    exe, Array.Empty<string>(), thuMucLamViec, thuMucGcc,
                    THOI_GIAN_CHAY_TOI_DA_MS, mh, true));

                string ra = (kq.Stdout + kq.Stderr).TrimEnd();
                if (kq.TimedOut)
                    ra += (ra.Length > 0 ? "\n" : "") + $"[Dừng: chương trình chạy quá {THOI_GIAN_CHAY_TOI_DA_MS / 1000} giây]";
                if (ra.Length == 0) ra = "(Chương trình không xuất ra kết quả nào)";

                SetStatus(ra, MAU_XANH);
            }
            catch (Exception ex)
            {
                SetStatus("Lỗi: " + ex.Message, MAU_DO);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static Encoding LayEncodingConsole()
        {
            try
            {
                return Encoding.GetEncoding(System.Globalization.CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
            }
            catch
            {
                return Encoding.UTF8;
            }
        }

        private record KetQuaTienTrinh(int ExitCode, string Stdout, string Stderr, bool TimedOut);

        // Chạy 1 tiến trình, đọc stdout/stderr, có timeout. Gọi từ luồng nền.
        private static KetQuaTienTrinh ChayTienTrinh(
            string file, string[] args, string thuMucLamViec, string thuMucPath,
            int timeoutMs, Encoding encoding, bool dongStdin)
        {
            var psi = new ProcessStartInfo
            {
                FileName = file,
                WorkingDirectory = thuMucLamViec,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = dongStdin,
                StandardOutputEncoding = encoding,
                StandardErrorEncoding = encoding
            };
            foreach (string a in args) psi.ArgumentList.Add(a);

            // Thêm thư mục MinGW vào PATH để tìm được các DLL (libstdc++, libgcc...)
            psi.Environment["PATH"] = thuMucPath + ";" + Environment.GetEnvironmentVariable("PATH");

            using var p = new Process { StartInfo = psi };
            p.Start();

            if (dongStdin) p.StandardInput.Close();      // chương trình đọc input sẽ nhận EOF, không bị treo

            var tOut = p.StandardOutput.ReadToEndAsync();
            var tErr = p.StandardError.ReadToEndAsync();

            bool timedOut = false;
            if (!p.WaitForExit(timeoutMs))
            {
                timedOut = true;
                try { p.Kill(true); } catch { }
            }
            p.WaitForExit();

            return new KetQuaTienTrinh(timedOut ? -1 : p.ExitCode, tOut.Result, tErr.Result, timedOut);
        }

        // =====================================================================
        //  TÌM TRÌNH BIÊN DỊCH GCC
        // =====================================================================
        private static string FileLuuDuongDan =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EditorC", "gcc_dir.txt");

        private static bool ThuMucCoGcc(string dir) =>
            !string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir) &&
            (File.Exists(Path.Combine(dir, "gcc.exe")) || File.Exists(Path.Combine(dir, "g++.exe")));

        private static string ChonTrinhBienDich(string dir, bool laFileC)
        {
            string gcc = Path.Combine(dir, "gcc.exe");
            string gpp = Path.Combine(dir, "g++.exe");
            if (laFileC) return File.Exists(gcc) ? gcc : gpp;
            return File.Exists(gpp) ? gpp : gcc;           // .cpp: ưu tiên g++ (có thư viện C++)
        }

        private string TimThuMucGcc()
        {
            // 1. Đường dẫn đã lưu từ lần trước
            try
            {
                if (File.Exists(FileLuuDuongDan))
                {
                    string saved = File.ReadAllText(FileLuuDuongDan).Trim();
                    if (ThuMucCoGcc(saved)) return saved;
                }
            }
            catch { }

            // 2. Biến môi trường PATH
            string path = Environment.GetEnvironmentVariable("PATH") ?? "";
            foreach (string d in path.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                string dir = d.Trim().Trim('"');
                if (ThuMucCoGcc(dir)) return dir;
            }

            // 3. Các vị trí cài đặt thường gặp (Dev-C++, MinGW, MSYS2, Code::Blocks...)
            string[] thuongGap =
            {
                @"C:\Program Files (x86)\Dev-Cpp\MinGW64\bin",
                @"C:\Program Files\Dev-Cpp\MinGW64\bin",
                @"C:\Program Files (x86)\Dev-Cpp\MinGW32\bin",
                @"C:\Dev-Cpp\MinGW64\bin",
                @"C:\MinGW\bin",
                @"C:\mingw64\bin",
                @"C:\msys64\ucrt64\bin",
                @"C:\msys64\mingw64\bin",
                @"C:\TDM-GCC-64\bin",
                @"C:\Program Files\CodeBlocks\MinGW\bin",
                @"C:\Program Files (x86)\CodeBlocks\MinGW\bin"
            };
            foreach (string dir in thuongGap)
                if (ThuMucCoGcc(dir)) return dir;

            // 4. Không thấy -> nhờ người dùng chỉ đường dẫn
            MessageBox.Show(
                "Không tìm thấy gcc.exe trên máy.\nHãy chọn file gcc.exe (hoặc g++.exe) của MinGW / Dev-C++.",
                TIEU_DE, MessageBoxButtons.OK, MessageBoxIcon.Information);

            using var dlg = new OpenFileDialog
            {
                Title = "Chọn gcc.exe hoặc g++.exe",
                Filter = "GCC (gcc.exe;g++.exe)|gcc.exe;g++.exe|Tất cả (*.*)|*.*"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return null;

            string chon = Path.GetDirectoryName(dlg.FileName);
            if (!ThuMucCoGcc(chon)) return null;

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FileLuuDuongDan));
                File.WriteAllText(FileLuuDuongDan, chon);
            }
            catch { }
            return chon;
        }
    }
}
