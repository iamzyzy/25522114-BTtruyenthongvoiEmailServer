using System.Text;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace bt;

public partial class Form1 : Form
{
    private string? duongDanFile;

    public Form1()
    {
        InitializeComponent();
    }

    private void btnChonFile_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog();
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            duongDanFile = dlg.FileName;
            lblFile.Text = Path.GetFileName(duongDanFile);
        }
    }

    private async void btnGui_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFrom.Text) ||
            string.IsNullOrWhiteSpace(txtAppPass.Text) ||
            string.IsNullOrWhiteSpace(txtTo.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ Gmail người gửi, Mật khẩu ứng dụng và địa chỉ người nhận.",
                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnGui.Enabled = false;
        txtLog.Clear();
        using var ms = new MemoryStream();

        try
        {
            // 1. Soạn thư
            var thu = new MimeMessage();
            thu.From.Add(MailboxAddress.Parse(txtFrom.Text.Trim()));
            thu.To.Add(MailboxAddress.Parse(txtTo.Text.Trim()));
            thu.Subject = txtSubject.Text; // tiếng Việt, tự mã hóa theo RFC 2047

            var than = new BodyBuilder { TextBody = txtBody.Text };
            if (!string.IsNullOrEmpty(duongDanFile))
            {
                than.Attachments.Add(duongDanFile); // tự đặt base64 và kiểu MIME
            }
            thu.Body = than.ToMessageBody();

            // 2. Gửi, ghi log giao thức vào bộ nhớ để hiện lên txtLog
            using var logger = new ProtocolLogger(ms, leaveOpen: true) { RedactSecrets = true };
            using var may = new SmtpClient(logger);

            // Bỏ dấu cách thừa trong App Password nếu copy trực tiếp từ Google
            string appPass = txtAppPass.Text.Replace(" ", "").Trim();

            await may.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await may.AuthenticateAsync(txtFrom.Text.Trim(), appPass);
            await may.SendAsync(thu);
            await may.DisconnectAsync(true);

            HienThiLog(ms);
            MessageBox.Show("Gửi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            HienThiLog(ms);
            MessageBox.Show("Lỗi: " + ex.Message, "Lỗi gửi email", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnGui.Enabled = true;
        }
    }

    private void HienThiLog(MemoryStream ms)
    {
        if (ms.Length == 0) return;
        string rawLog = Encoding.UTF8.GetString(ms.ToArray());
        txtLog.Text = rawLog.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
    }
}
