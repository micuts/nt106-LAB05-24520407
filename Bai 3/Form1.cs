using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using MailKit;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenPop.Mime;
using OpenPop.Pop3;
namespace Bai_3
{
    public partial class Form1 : Form
    {
        private Pop3Client pop3Client;
        private List<OpenPop.Mime.Message> messages;
        public Form1()
        {
            InitializeComponent();
            this.pwd_txt.PasswordChar = '*';
        }

        private void login_btn_Click(object sender, EventArgs e)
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

        private void email_text_TextChanged(object sender, EventArgs e)
        {

        }

        private void bt_login_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            string server = "pop.gmail.com"; 
            int port = 995; 
            string username = email_text.Text; 
            string password = pwd_txt.Text; 
            int limit = 5;       
            pop3Client = new Pop3Client();

            try
            {
                pop3Client.Connect(server, port, true);
                pop3Client.Authenticate(username, password); 

                int messageCount = pop3Client.GetMessageCount(); 
                int startIndex = messageCount - limit + 1;
                int endIndex = messageCount;
                lblTotalValue.Text = messageCount.ToString();
                lblRecentValue.Text = "0";

                dataGridView1.Columns.Add("Subject", "Subject");
                dataGridView1.Columns.Add("From", "From");
                dataGridView1.Columns.Add("Date", "Date");
                dataGridView1.Columns["Subject"].ReadOnly = true;
                dataGridView1.Columns["From"].ReadOnly = true;
                dataGridView1.Columns["Date"].ReadOnly = true;

               
                for (int i = endIndex; i >= startIndex; i--)
                {
                    OpenPop.Mime.Message message = pop3Client.GetMessage(i); 
                    string subject = message.Headers.Subject;
                    string from = message.Headers.From.Address; 
                    DateTime date = message.Headers.DateSent;

        
                    dataGridView1.Rows.Add(subject, from, date);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message); 
            }
            finally
            {
                if (pop3Client != null && pop3Client.Connected)
                    pop3Client.Disconnect(); 
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (((CheckBox)sender).Checked)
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
