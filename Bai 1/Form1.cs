using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net; 
using System.Net.Mail;

namespace Bai_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void to_Text_TextChanged(object sender, EventArgs e)
        {

        }

        private void subject_txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void body_txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void from_Text_TextChanged(object sender, EventArgs e)
        {
        }


        private void btn_send_Click(object sender, EventArgs e)
        {
 
            const string appPassword = "seqt soio vrkp qhfn";
            string fromEmail = from_Text.Text;
            string toEmail = to_Text.Text;
            string subject = subject_txt.Text;
            string body = body_txt.Text;
            if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(toEmail) || string.IsNullOrEmpty(appPassword))
            {
                MessageBox.Show("Vui lòng điền đầy đủ địa chỉ email và đảm bảo Mật khẩu Ứng dụng đã được cung cấp.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MailMessage message = new MailMessage())
                {
                    message.From = new MailAddress(fromEmail, "Người Gửi Ứng Dụng");
                    message.To.Add(new MailAddress(toEmail));
                    message.Subject = subject;
                    message.Body = body;
                    message.IsBodyHtml = false;

                    using (SmtpClient client = new SmtpClient("smtp.gmail.com", 587))
                    {
                        client.EnableSsl = true;
                        client.UseDefaultCredentials = false;

                        client.Credentials = new NetworkCredential(fromEmail, appPassword);

                        client.Timeout = 10000; 
                        client.Send(message);

                        MessageBox.Show("Email đã được gửi thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gửi email: {ex.Message}\n\nVui lòng kiểm tra lại:\n1. Tài khoản đã bật Xác minh 2 bước chưa.\n2. Kết nối mạng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}