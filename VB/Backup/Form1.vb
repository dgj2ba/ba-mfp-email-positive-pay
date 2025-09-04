Imports System.Net.Mail
Public Class Form1

   Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
      Me.Visible = False
      For i = 0 To My.Application.CommandLineArgs.Count - 1
         'MsgBox(My.Application.CommandLineArgs.Item(i))
         If UCase(My.Application.CommandLineArgs.Item(i)) = "TEST" Then
            SendMailTEST()
            Me.Visible = False
            Exit Sub
         End If
      Next

      SendMail()
   End Sub
   Public Sub SendMail()
      Me.Visible = False
      Dim mail As New MailMessage()
      mail.From = New MailAddress("julie.grimes@beasleyallen.com")
      mail.Bcc.Add("todd.wall@beasleyallen.com")
      mail.To.Add("julie.grimes@beasleyallen.com")
        'mail.To.Add("flora.johnson@beasleyallen.com")
      mail.To.Add("lisa.harris@beasleyallen.com")
        mail.To.Add("kristen.piatek@beasleyallen.com")
        mail.To.Add("loretta.williams@beasleyallen.com")
        mail.Subject = "Positive Pay"
      mail.Body = "Please respond to all if you are handling Positive Pay today" 'This can be HTML
      mail.IsBodyHtml = True
      'mail.Attachments.Add(New Attachment("Monthly Statistics.pdf"))
      Dim smtp As New SmtpClient("tomahawk")
      'smtp.Credentials = New System.Net.NetworkCredential("username", "password")
      smtp.Send(mail)
      mail.Dispose()
      Me.Dispose()
   End Sub
   Public Sub SendMailTEST()
      Me.Visible = False
      Dim mail As New MailMessage()
      mail.From = New MailAddress("julie.grimes@beasleyallen.com")
      mail.Bcc.Add("todd.wall@beasleyallen.com")
      mail.To.Add("julie.grimes@beasleyallen.com")
      mail.Subject = "TEST - Positive Pay"
      mail.Body = "TEST - Please respond to all if you are handling Positive Pay today" 'This can be HTML
      mail.IsBodyHtml = True
      'mail.Attachments.Add(New Attachment("Monthly Statistics.pdf"))
      Dim smtp As New SmtpClient("tomahawk")
      'smtp.Credentials = New System.Net.NetworkCredential("username", "password")
      smtp.Send(mail)
      mail.Dispose()
      Me.Dispose()
   End Sub
End Class
