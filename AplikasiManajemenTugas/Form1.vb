Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports MySql.Data.MySqlClient

Public Class Form1

    '========================
    ' DEKLARASI
    '========================
    Private MainGrid As New TableLayoutPanel
    Private PanelKiri As New Panel
    Private PanelKanan As New Panel
    Private PanelLoginWrap As New Panel

    Private txtUserLogin As New TextBox
    Private txtPassLogin As New TextBox
    Private chkShowPassLogin As New CheckBox
    Private btnMasuk As New Button
    Private lblClose As New Label

    '========================
    ' LOAD FORM
    '========================
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(950, 550)
        Me.DoubleBuffered = True

        BuatLayoutPasti()

        AddHandler btnMasuk.Click, AddressOf ProsesLogin
        AddHandler chkShowPassLogin.CheckedChanged,
            Sub() txtPassLogin.UseSystemPasswordChar = Not chkShowPassLogin.Checked
        AddHandler txtUserLogin.KeyDown, AddressOf EnterKeyLogin
        AddHandler txtPassLogin.KeyDown, AddressOf EnterKeyLogin
        AddHandler lblClose.Click, Sub() Application.Exit()

        AddHandler PanelKiri.Paint, AddressOf PanelKiri_Paint
        AddHandler PanelKiri.MouseDown, AddressOf Panel_MouseDown
    End Sub

    Private Sub EnterKeyLogin(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then btnMasuk.PerformClick()
    End Sub

    '========================
    ' LAYOUT (DESAIN KAYA)
    '========================
    Sub BuatLayoutPasti()
        MainGrid.Dock = DockStyle.Fill
        MainGrid.ColumnCount = 2
        MainGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 420))
        MainGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Me.Controls.Add(MainGrid)

        '===== PANEL KIRI =====
        PanelKiri.Dock = DockStyle.Fill
        MainGrid.Controls.Add(PanelKiri, 0, 0)

        Dim pnlText As New Panel With {
            .Size = New Size(380, 250),
            .Location = New Point(20, 150),
            .BackColor = Color.Transparent
        }
        PanelKiri.Controls.Add(pnlText)

        Dim lblJudulKiri As New Label With {
            .Text = "MANAJEMEN" & vbCrLf & "TUGAS",
            .Font = New Font("Segoe UI", 28, FontStyle.Bold),
            .ForeColor = Color.White,
            .AutoSize = True,
            .Dock = DockStyle.Top
        }
        pnlText.Controls.Add(lblJudulKiri)

        Dim lblSubKiri As New Label With {
            .Text = "Aplikasi produktivitas" & vbCrLf & "akademik terbaik.",
            .Font = New Font("Segoe UI", 12),
            .ForeColor = Color.LightGray,
            .AutoSize = True,
            .Dock = DockStyle.Top,
            .Padding = New Padding(0, 20, 0, 0)
        }
        pnlText.Controls.Add(lblSubKiri)

        '===== PANEL KANAN =====
        PanelKanan.Dock = DockStyle.Fill
        PanelKanan.BackColor = Color.White
        MainGrid.Controls.Add(PanelKanan, 1, 0)

        lblClose.Text = "✕"
        lblClose.Font = New Font("Arial", 18)
        lblClose.ForeColor = Color.Gray
        lblClose.Location = New Point(480, 10)
        lblClose.Cursor = Cursors.Hand
        PanelKanan.Controls.Add(lblClose)

        '===== LOGIN WRAP =====
        PanelLoginWrap.Size = New Size(350, 480)
        PanelLoginWrap.Location = New Point(80, 50)
        PanelKanan.Controls.Add(PanelLoginWrap)

        Dim lblHead As New Label With {
            .Text = "Selamat Datang!",
            .Font = New Font("Segoe UI", 24, FontStyle.Bold),
            .ForeColor = Color.FromArgb(30, 41, 59),
            .Location = New Point(0, 20),
            .AutoSize = True
        }
        PanelLoginWrap.Controls.Add(lblHead)

        Dim lblSub As New Label With {
            .Text = "Silakan login untuk melanjutkan.",
            .Font = New Font("Segoe UI", 10),
            .ForeColor = Color.Gray,
            .Location = New Point(5, 70),
            .AutoSize = True
        }
        PanelLoginWrap.Controls.Add(lblSub)

        BuatInput(PanelLoginWrap, "Username", txtUserLogin, 0, 130, False)
        BuatInput(PanelLoginWrap, "Password", txtPassLogin, 0, 210, True)

        chkShowPassLogin.Text = "Tampilkan Password"
        chkShowPassLogin.Font = New Font("Segoe UI", 9)
        chkShowPassLogin.ForeColor = Color.Gray
        chkShowPassLogin.Location = New Point(5, 275)
        PanelLoginWrap.Controls.Add(chkShowPassLogin)

        btnMasuk.Text = "MASUK"
        btnMasuk.Size = New Size(350, 50)
        btnMasuk.Location = New Point(0, 320)
        btnMasuk.FlatStyle = FlatStyle.Flat
        btnMasuk.FlatAppearance.BorderSize = 0
        btnMasuk.BackColor = Color.FromArgb(37, 99, 235)
        btnMasuk.ForeColor = Color.White
        btnMasuk.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnMasuk.Cursor = Cursors.Hand
        PanelLoginWrap.Controls.Add(btnMasuk)
    End Sub

    '===== INPUT HELPER (GARIS BAWAH) =====
    Sub BuatInput(wadah As Panel, judul As String, txt As TextBox, x As Integer, y As Integer, isPass As Boolean)
        Dim lbl As New Label With {
            .Text = judul,
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .ForeColor = Color.Gray,
            .Location = New Point(x, y),
            .AutoSize = True
        }
        wadah.Controls.Add(lbl)

        txt.BorderStyle = BorderStyle.None
        txt.Font = New Font("Segoe UI", 11)
        txt.Location = New Point(x, y + 20)
        txt.Size = New Size(350, 25)
        If isPass Then txt.UseSystemPasswordChar = True
        wadah.Controls.Add(txt)

        Dim line As New Panel With {
            .Size = New Size(350, 2),
            .BackColor = Color.LightGray,
            .Location = New Point(x, y + 45)
        }
        wadah.Controls.Add(line)

        AddHandler txt.Enter, Sub() line.BackColor = Color.FromArgb(37, 99, 235)
        AddHandler txt.Leave, Sub() line.BackColor = Color.LightGray
    End Sub

    '========================
    ' LOGIN LOGIC
    '========================
    Sub ProsesLogin()
        If txtUserLogin.Text = "" Or txtPassLogin.Text = "" Then
            MessageBox.Show("Username dan Password wajib diisi!", "Peringatan")
            Exit Sub
        End If

        Try
            ModuleKoneksi.Koneksi()
            Dim q As String = "SELECT * FROM users WHERE username=@u AND password=@p"
            cmd = New MySqlCommand(q, conn)
            cmd.Parameters.AddWithValue("@u", txtUserLogin.Text)
            cmd.Parameters.AddWithValue("@p", txtPassLogin.Text)

            dr = cmd.ExecuteReader()

            If dr.HasRows Then
                MessageBox.Show("Login Berhasil!", "Sukses")
                FormMenu.Show()
                Me.Hide()
            Else
                MessageBox.Show("Username atau Password salah!", "Gagal")
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    '========================
    ' VISUAL
    '========================
    Private Sub PanelKiri_Paint(sender As Object, e As PaintEventArgs)
        Using br As New LinearGradientBrush(PanelKiri.ClientRectangle,
                                           Color.FromArgb(15, 23, 42),
                                           Color.FromArgb(30, 58, 138), 45)
            e.Graphics.FillRectangle(br, PanelKiri.ClientRectangle)
        End Using
    End Sub

    <DllImport("user32.dll")>
    Private Shared Sub ReleaseCapture()
    End Sub
    <DllImport("user32.dll")>
    Private Shared Sub SendMessage(hWnd As IntPtr, wMsg As Integer, wParam As Integer, lParam As Integer)
    End Sub
    Private Sub Panel_MouseDown(sender As Object, e As MouseEventArgs)
        ReleaseCapture()
        SendMessage(Me.Handle, &H112, &HF012, 0)
    End Sub

End Class
