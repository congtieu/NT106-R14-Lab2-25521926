using System;
using System.IO; // Bắt buộc có thư viện này để thao tác File
using System.Windows.Forms;

namespace NT106.R14._1_Lab02_25521926
{
    public partial class FormBai2 : Form
    {
        public FormBai2()
        {
            InitializeComponent();
        }

        // 1. Xử lý nút READ FROM FILE
        private void btnRead_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            ofd.Title = "Select a text file";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Lấy thông tin thuộc tính của File
                    FileInfo fileInfo = new FileInfo(ofd.FileName);

                    // Hiển thị Tên file, Kích thước (bytes), Đường dẫn (URL)
                    tbFileName.Text = fileInfo.Name;               // Tên file (vd: test2.txt)
                    tbSize.Text = $"{fileInfo.Length} bytes";     // Kích thước (vd: 34 bytes)
                    tbURL.Text = fileInfo.FullName;                // Đường dẫn đầy đủ

                    // Đọc toàn bộ nội dung file
                    string content = "";
                    using (StreamReader sr = new StreamReader(ofd.FileName))
                    {
                        content = sr.ReadToEnd();
                    }

                    // Hiển thị nội dung lên RichTextBox bên phải
                    rtbContent.Text = content;

                    // --- TÍNH TOÁN THỐNG KÊ ---

                    // 1. Tính số dòng (Line count)
                    string[] lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                    int lineCount = lines.Length;

                    // 2. Tính số từ (Words count)
                    char[] separators = new char[] { ' ', '\t', '\r', '\n' };
                    string[] words = content.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    int wordCount = words.Length;

                    // 3. Tính số ký tự (Character count)
                    int charCount = content.Length;

                    // Hiển thị kết quả ra các TextBox
                    tbLines.Text = lineCount.ToString();
                    tbWords.Text = wordCount.ToString();
                    tbChars.Text = charCount.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi đọc file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 2. Xử lý nút EXIT
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}