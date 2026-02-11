Imports System.Drawing.Drawing2D

Public Class LOGINForm

    Private Sub LOGINForm_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        Dim brush As New LinearGradientBrush(Me.ClientRectangle,
                                         Color.FromArgb(244, 182, 62),   ' Gold
                                         Color.FromArgb(198, 134, 66),   ' Caramel
                                         90)
        e.Graphics.FillRectangle(brush, Me.ClientRectangle)
    End Sub
    Private Sub RoundPanel(panel As Panel)
        Dim path As New GraphicsPath()
        path.StartFigure()
        path.AddArc(New Rectangle(0, 0, 30, 30), 180, 90)
        path.AddArc(New Rectangle(panel.Width - 30, 0, 30, 30), 270, 90)
        path.AddArc(New Rectangle(panel.Width - 30, panel.Height - 30, 30, 30), 0, 90)
        path.AddArc(New Rectangle(0, panel.Height - 30, 30, 30), 90, 90)
        path.CloseFigure()
        panel.Region = New Region(path)
    End Sub
    Private Sub LOGINForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RoundPanel(pnlCard)
    End Sub

    Private Sub RoundPicture(pic As PictureBox)
        Dim path As New GraphicsPath()
        path.AddEllipse(0, 0, pic.Width, pic.Height)
        pic.Region = New Region(path)
    End Sub
    Private Sub LOGINForm_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        RoundPicture(PictureBox1)
    End Sub

    Private Sub btnLogin_MouseEnter(sender As Object, e As EventArgs) Handles btnLogin.MouseEnter
        btnLogin.BackColor = Color.FromArgb(43, 26, 18)
    End Sub

    Private Sub btnLogin_MouseLeave(sender As Object, e As EventArgs) Handles btnLogin.MouseLeave
        btnLogin.BackColor = Color.FromArgb(74, 44, 26)
    End Sub

    Private Sub btnExit_Click_1(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim result = MessageBox.Show("Are you sure you want to exit?", "Closing Exams",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub btnReset_Click_1(sender As Object, e As EventArgs) Handles btnReset.Click
        txtPassword.Clear()
        txtUsername.Clear()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "admin" And txtPassword.Text = "admin" Then
            DashboardForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("You have entered an incorrect login details", "Closing Exams",
                            MessageBoxButtons.OK, MessageBoxIcon.Question)
        End If
    End Sub
End Class