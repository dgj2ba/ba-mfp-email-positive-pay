Imports System.Net.Mail
Public Class Form1
    Public sO365Email As String
    Public sO365Password As String
    Public sHost As String
    Public sPort As String
    Public sEnableSSL As String
    Public sSendTestEmail As String

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Visible = False

        For i = 0 To My.Application.CommandLineArgs.Count - 1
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
        mail.From = New MailAddress("ProLawAgent@beasleyallen.com")
        mail.Bcc.Add("don.gilliland@beasleyallen.com")

        'mail.To.Add("Scott.Barton@beasleyallen.com")
        'mail.Bcc.Add("techsupport@beasleyallen.com")
        mail.To.Add("Michelle.Parks@beasleyallen.com")
        mail.To.Add("Debbie.Cunningham@beasleyallen.com")
        mail.To.Add("loretta.williams@beasleyallen.com")
        mail.To.Add("Shelley.Thomas@beasleyallen.com")
        mail.To.Add("Jackie.Killough@beasleyallen.com")

        mail.Subject = "Positive Pay"
        mail.Body = "Please respond to all if you are handling Positive Pay today" 'This can be HTML
        mail.IsBodyHtml = True

        ' Dim smtp As New SmtpClient("SMTP.OFFICE365.COM")
        ' smtp.UseDefaultCredentials = True
        ' smtp.EnableSsl = True
        ' smtp.Port = 587
        ' smtp.Credentials = New System.Net.NetworkCredential("ProLawAgent@beasleyallen.com", "sumtingwongwitU2")

        Dim smtp As New SmtpClient("RELAY.BWAMC.COM")
        smtp.UseDefaultCredentials = False
        smtp.EnableSsl = False
        smtp.Port = 25
        'smtp.Credentials = New System.Net.NetworkCredential("ProLawAgent@beasleyallen.com", "sumtingwongwitU2")
        smtp.Send(mail)
        mail.Dispose()
        Me.Dispose()
    End Sub
    Public Sub SendMailTEST()
        Exit Sub

        'This needs to be updated with the email code from the procedure SendMail above
        Me.Visible = False
        Dim mail As New MailMessage()
        mail.From = New MailAddress("Michelle.Parks@beasleyallen.com")
        mail.Bcc.Add("don.gilliland@beasleyallen.com")
        ' mail.Bcc.Add("todd.wall@beasleyallen.com")
        ' mail.To.Add("Michelle.Parks@beasleyallen.com")
        mail.Subject = "TEST - Positive Pay"
        mail.Body = "TEST - Please respond to all if you are handling Positive Pay today" 'This can be HTML
        mail.IsBodyHtml = True
        'mail.Attachments.Add(New Attachment("Monthly Statistics.pdf"))
        'Dim smtp As New SmtpClient("EX1")
        Dim smtp As New SmtpClient("SMTP.OFFICE365.COM")
        'smtp.Credentials = New System.Net.NetworkCredential("username", "password")
        smtp.Send(mail)
        mail.Dispose()
        Me.Dispose()
    End Sub
End Class
