using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using System.Diagnostics;
using MailKit;
using OpenPop.Mime;
using OpenPop.Pop3;
// using static System.Windows.Forms.VisualStyles.VisualStyleElement; // Không cần thiết

namespace Bai_2
{
    public partial class Form1 : Form
    {
        // Khai báo client ở cấp độ class để tái sử dụng trong sự kiện CellClick
        private ImapClient _client = null;

        // CẤU HÌNH IMAP SERVER CHO GMAIL
        private const string ImapServer = "imap.gmail.com";
        private const int ImapPort = 993;

        public Form1()
        {
            InitializeComponent();
            InitializeDataGridView();
            // Đăng ký sự kiện CellClick cho DataGridView
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);

            // Thiết lập pwd_txt để ẩn mật khẩua
            this.pwd_txt.PasswordChar = '*';
        }

        private void InitializeDataGridView()
        {
        }

        private async void login_btn_Click(object sender, EventArgs e)
        {
            
            lblTotalValue.Text = "Đang tải...";
            lblRecentValue.Text = "Đang tải...";

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
            var client = new ImapClient();
            client.Connect("imap.gmail.com", 993, true);
            client.Authenticate(email_text.Text, pwd_txt.Text);
            dataGridView1.Columns.Add("Subject", "Subject");
            dataGridView1.Columns.Add("From", "From");
            dataGridView1.Columns.Add("Date", "Date");
            dataGridView1.Columns["Subject"].ReadOnly = true;
            dataGridView1.Columns["From"].ReadOnly = true;
            dataGridView1.Columns["Date"].ReadOnly = true;
            int limit = 0;
            var inbox = client.Inbox;
            inbox.Open(FolderAccess.ReadOnly);
            int totalMessages = inbox.Count;
            lblTotalValue.Text = totalMessages.ToString();
            int recentMessages = inbox.Search(MailKit.Search.SearchQuery.NotSeen).Count;
            lblRecentValue.Text = recentMessages.ToString();
            for (int i = inbox.Count - 1; i > 0; i--)
            {
                limit++;
                var message = inbox.GetMessage(i);
                string subject = message.Subject;
                string from = message.From.ToString();
                DateTime date = message.Date.DateTime;
                dataGridView1.Rows.Add(subject, from, date);
                if (limit == 5)
                {
                    break;
                }
            }

        }

        // Xử lý sự kiện click để xem chi tiết email
        private async void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        // Phương thức hiển thị chi tiết email

        private void email_txt_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblTotalValue_Click(object sender, EventArgs e) { }
        private void lblRecentValue_Click(object sender, EventArgs e) { }
        private void pwd_txt_TextChanged(object sender, EventArgs e) { }

        private void cb_show_pass_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_show_pass.Checked)
            {
                pwd_txt.PasswordChar = '\0';
            }
            else
            {
                pwd_txt.PasswordChar = '*';
            }
        }
    }
}