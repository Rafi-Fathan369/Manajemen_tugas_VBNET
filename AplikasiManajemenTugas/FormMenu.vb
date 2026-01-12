Imports System.Drawing.Drawing2D
Imports MySql.Data.MySqlClient

Public Class FormMenu

    '===========================================================
    ' 1. DEKLARASI GLOBAL
    '===========================================================
    Private MainGrid As New TableLayoutPanel
    Private PanelSidebar As New Panel
    Private PanelContent As New Panel
    Private PanelHeader As New Panel
    Private PanelStatsContainer As New FlowLayoutPanel
    Private PanelTabelContainer As New Panel

    'Widgets
    Private lblJam As New Label
    Private lblTanggal As New Label
    Private lblSapa As New Label
    Private lblSubSapa As New Label

    'Navigasi
    Private btnNavDashboard As New Button
    Private btnNavTugas As New Button
    Private btnNavLaporan As New Button
    Private btnNavLogout As New Button

    'Data
    Private dgvRecent As New DataGridView
    Private TimerJam As New Timer

    '===========================================================
    ' 2. INITIALIZATION
    '===========================================================
    Private Sub FormMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
        Me.WindowState = FormWindowState.Maximized
        Me.Font = New Font("Segoe UI", 10)
        Me.DoubleBuffered = True
        Me.AutoScaleMode = AutoScaleMode.Dpi

        BuatLayoutFinal()
        UpdateDashboard()

        'Timer
        AddHandler TimerJam.Tick, AddressOf TimerJam_Tick
        TimerJam.Interval = 1000
        TimerJam.Start()

        'Buttons
        AddHandler btnNavDashboard.Click, AddressOf btnNavDashboard_Click
        AddHandler btnNavTugas.Click, AddressOf btnNavTugas_Click
        AddHandler btnNavLaporan.Click, AddressOf btnNavLaporan_Click
        AddHandler btnNavLogout.Click, AddressOf btnNavLogout_Click
    End Sub

    Private Sub FormMenu_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible Then UpdateDashboard()
    End Sub

    Private Sub TimerJam_Tick(sender As Object, e As EventArgs)
        lblJam.Text = DateTime.Now.ToString("HH:mm:ss")
        lblTanggal.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy")
    End Sub

    Sub UpdateDashboard()
        HitungStatistik()
        TampilTugasTerbaru()
    End Sub

    '===========================================================
    ' 3. DESAIN LAYOUT (SPACING DIPERLEGA)
    '===========================================================
    Sub BuatLayoutFinal()
        'A. Grid Utama
        MainGrid.Dock = DockStyle.Fill
        MainGrid.ColumnCount = 2
        MainGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 280))
        MainGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Me.Controls.Add(MainGrid)

        '--- SIDEBAR (DARK) ---
        PanelSidebar.Dock = DockStyle.Fill
        PanelSidebar.BackColor = Color.FromArgb(30, 30, 45)
        MainGrid.Controls.Add(PanelSidebar, 0, 0)

        'HEADER SIDEBAR (DIPERLEGA JADI 140px)
        Dim pnlBrand As New Panel
        pnlBrand.Dock = DockStyle.Top
        pnlBrand.Height = 140
        pnlBrand.BackColor = Color.FromArgb(25, 25, 35)
        pnlBrand.Padding = New Padding(0, 20, 0, 0) 'Padding Atas biar turun dikit

        Dim lblBrand As New Label
        lblBrand.Text = "STUDENT" & vbCrLf & "APP"
        lblBrand.ForeColor = Color.White
        lblBrand.Font = New Font("Segoe UI", 22, FontStyle.Bold)
        lblBrand.Dock = DockStyle.Fill
        lblBrand.TextAlign = ContentAlignment.TopCenter 'Rata Atas Tengah
        pnlBrand.Controls.Add(lblBrand)
        PanelSidebar.Controls.Add(pnlBrand)

        'Menu Items
        BuatTombolMenu(btnNavDashboard, "  DASHBOARD", True)
        BuatTombolMenu(btnNavTugas, "  KELOLA TUGAS", False)
        BuatTombolMenu(btnNavLaporan, "  LAPORAN", False)

        'Logout
        Dim pnlBawah As New Panel
        pnlBawah.Dock = DockStyle.Bottom
        pnlBawah.Height = 80
        btnNavLogout.Text = "LOGOUT"
        btnNavLogout.Dock = DockStyle.Fill
        btnNavLogout.FlatStyle = FlatStyle.Flat
        btnNavLogout.FlatAppearance.BorderSize = 0
        btnNavLogout.ForeColor = Color.FromArgb(244, 67, 54)
        btnNavLogout.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnNavLogout.Cursor = Cursors.Hand
        pnlBawah.Controls.Add(btnNavLogout)
        PanelSidebar.Controls.Add(pnlBawah)


        '--- KONTEN KANAN ---
        PanelContent.Dock = DockStyle.Fill
        PanelContent.BackColor = Color.FromArgb(242, 247, 255)
        PanelContent.Padding = New Padding(30)
        MainGrid.Controls.Add(PanelContent, 1, 0)

        'HEADER AREA
        PanelHeader.Dock = DockStyle.Top
        PanelHeader.Height = 120 'Ditinggikan biar sub-judul muat
        PanelHeader.BackColor = Color.Transparent
        PanelContent.Controls.Add(PanelHeader)

        'Jam (Kanan)
        Dim pnlJamArea As New Panel
        pnlJamArea.Dock = DockStyle.Right
        pnlJamArea.Width = 400
        pnlJamArea.BackColor = Color.Transparent
        PanelHeader.Controls.Add(pnlJamArea)

        lblJam.Text = "00:00:00"
        lblJam.Font = New Font("Segoe UI", 36, FontStyle.Bold)
        lblJam.ForeColor = Color.FromArgb(40, 40, 60)
        lblJam.Dock = DockStyle.Top
        lblJam.Height = 65
        lblJam.TextAlign = ContentAlignment.MiddleRight
        pnlJamArea.Controls.Add(lblJam)

        lblTanggal.Text = "..."
        lblTanggal.Font = New Font("Segoe UI", 12)
        lblTanggal.ForeColor = Color.Gray
        lblTanggal.Dock = DockStyle.Top
        lblTanggal.TextAlign = ContentAlignment.MiddleRight
        pnlJamArea.Controls.Add(lblTanggal)

        'Sapaan (Kiri)
        Dim pnlSapa As New Panel
        pnlSapa.Dock = DockStyle.Fill
        pnlSapa.BackColor = Color.Transparent
        PanelHeader.Controls.Add(pnlSapa)
        pnlSapa.BringToFront()

        lblSapa.Text = "Halo, Mahasiswa!"
        lblSapa.Font = New Font("Segoe UI", 28, FontStyle.Bold)
        lblSapa.ForeColor = Color.FromArgb(40, 40, 60)
        lblSapa.AutoSize = True
        lblSapa.Location = New Point(0, 10)
        pnlSapa.Controls.Add(lblSapa)

        'Sub Judul (Posisi Y=75 Biar tidak nabrak)
        lblSubSapa.Text = "Selamat datang di sistem manajemen tugas."
        lblSubSapa.Font = New Font("Segoe UI", 12)
        lblSubSapa.ForeColor = Color.Gray
        lblSubSapa.AutoSize = True
        lblSubSapa.Location = New Point(5, 75)
        pnlSapa.Controls.Add(lblSubSapa)


        '--- KARTU STATISTIK (TINGGI 140px) ---
        PanelStatsContainer.Dock = DockStyle.Top
        PanelStatsContainer.Height = 170 'Wadah ditinggikan dikit
        PanelStatsContainer.BackColor = Color.Transparent
        PanelStatsContainer.Padding = New Padding(0, 15, 0, 0)
        PanelContent.Controls.Add(PanelStatsContainer)
        PanelStatsContainer.BringToFront()

        'Kartu Boxed (Lebih Aman)
        BuatKartuBoxed("Total Tugas", "0", Color.FromArgb(78, 115, 223), "lblTotal", "📊")
        BuatKartuBoxed("Proses", "0", Color.FromArgb(246, 194, 62), "lblProses", "⏳")
        BuatKartuBoxed("Selesai", "0", Color.FromArgb(28, 200, 138), "lblSelesai", "✅")


        '--- TABEL ---
        PanelTabelContainer.Dock = DockStyle.Fill
        PanelTabelContainer.BackColor = Color.White
        PanelTabelContainer.Padding = New Padding(1)

        Dim pnlSpacer As New Panel
        pnlSpacer.Dock = DockStyle.Top
        pnlSpacer.Height = 30
        pnlSpacer.BackColor = Color.Transparent
        PanelContent.Controls.Add(pnlSpacer)
        pnlSpacer.BringToFront()

        PanelContent.Controls.Add(PanelTabelContainer)
        PanelTabelContainer.BringToFront()

        Dim lblTabelJudul As New Label
        lblTabelJudul.Text = "Aktivitas Terbaru"
        lblTabelJudul.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblTabelJudul.ForeColor = Color.FromArgb(60, 60, 80)
        lblTabelJudul.Dock = DockStyle.Top
        lblTabelJudul.Height = 45
        lblTabelJudul.Padding = New Padding(15, 10, 0, 0)
        lblTabelJudul.BackColor = Color.White
        PanelTabelContainer.Controls.Add(lblTabelJudul)

        dgvRecent.Dock = DockStyle.Fill
        dgvRecent.BackgroundColor = Color.White
        dgvRecent.BorderStyle = BorderStyle.None
        dgvRecent.EnableHeadersVisualStyles = False
        dgvRecent.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252)
        dgvRecent.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black
        dgvRecent.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvRecent.ColumnHeadersHeight = 50
        dgvRecent.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 230, 255)
        dgvRecent.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvRecent.RowTemplate.Height = 45
        dgvRecent.RowHeadersVisible = False
        dgvRecent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRecent.ReadOnly = True

        AddHandler dgvRecent.CellFormatting, AddressOf dgvRecent_CellFormatting
        PanelTabelContainer.Controls.Add(dgvRecent)
    End Sub

    '--- HELPER ---
    Sub BuatTombolMenu(btn As Button, teks As String, aktif As Boolean)
        btn.Text = teks
        btn.Dock = DockStyle.Top
        btn.Height = 65
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btn.TextAlign = ContentAlignment.MiddleLeft
        btn.Padding = New Padding(20, 0, 0, 0)
        btn.Cursor = Cursors.Hand

        If aktif Then
            btn.BackColor = Color.FromArgb(50, 50, 70)
            btn.ForeColor = Color.White
            Dim line As New Panel
            line.Width = 5
            line.Dock = DockStyle.Left
            line.BackColor = Color.FromArgb(78, 115, 223)
            btn.Controls.Add(line)
        Else
            btn.BackColor = Color.Transparent
            btn.ForeColor = Color.FromArgb(180, 180, 200)
        End If
        PanelSidebar.Controls.Add(btn)
        btn.BringToFront()
    End Sub

    Sub BuatKartuBoxed(judul As String, angka As String, warna As Color, namaLabel As String, ikon As String)
        Dim pnl As New Panel
        pnl.Size = New Size(320, 140) 'TINGGI IDEAL
        pnl.BackColor = Color.White
        pnl.Margin = New Padding(0, 0, 30, 0)

        '1. PANEL IKON (KIRI)
        Dim pnlKiri As New Panel
        pnlKiri.Width = 100
        pnlKiri.Dock = DockStyle.Left
        pnlKiri.BackColor = warna
        pnl.Controls.Add(pnlKiri)

        Dim lblIkon As New Label
        lblIkon.Text = ikon
        lblIkon.Font = New Font("Segoe UI Emoji", 36)
        lblIkon.ForeColor = Color.White
        lblIkon.AutoSize = False
        lblIkon.Dock = DockStyle.Fill
        lblIkon.TextAlign = ContentAlignment.MiddleCenter
        pnlKiri.Controls.Add(lblIkon)

        '2. PANEL TEKS (KANAN)
        Dim pnlKanan As New Panel
        pnlKanan.Dock = DockStyle.Fill
        pnlKanan.Padding = New Padding(15, 15, 0, 0)
        pnl.Controls.Add(pnlKanan)

        'Angka (Tinggi diperbesar jadi 65px biar ga kepotong)
        Dim lblAngka As New Label
        lblAngka.Text = angka
        lblAngka.Name = namaLabel
        lblAngka.Font = New Font("Segoe UI", 32, FontStyle.Bold)
        lblAngka.ForeColor = Color.FromArgb(40, 40, 60)
        lblAngka.Dock = DockStyle.Top
        lblAngka.Height = 65
        pnlKanan.Controls.Add(lblAngka)

        'Judul
        Dim lblJudul As New Label
        lblJudul.Text = judul.ToUpper()
        lblJudul.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblJudul.ForeColor = Color.Gray
        lblJudul.Dock = DockStyle.Top
        pnlKanan.Controls.Add(lblJudul)

        pnlKanan.BringToFront()
        PanelStatsContainer.Controls.Add(pnl)
    End Sub

    '===========================================================
    ' 4. LOGIKA NAVIGASI DAN DATA
    '===========================================================
    Private Sub btnNavTugas_Click(sender As Object, e As EventArgs)
        FormManajemen.Show()
        Me.Hide()
    End Sub

    Private Sub btnNavDashboard_Click(sender As Object, e As EventArgs)
        UpdateDashboard()
    End Sub

    Private Sub btnNavLaporan_Click(sender As Object, e As EventArgs)
        FormLaporan.Show()
        Me.Hide()
    End Sub

    Private Sub btnNavLogout_Click(sender As Object, e As EventArgs)
        If MessageBox.Show("Keluar aplikasi?", "Konfirmasi", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Form1.Show()
            Me.Close()
        End If
    End Sub

    Sub HitungStatistik()
        Try
            ModuleKoneksi.Koneksi()
            Dim Hitung = Function(q As String) As String
                             Dim cmd As New MySqlCommand(q, ModuleKoneksi.conn)
                             Dim res = cmd.ExecuteScalar()
                             Return If(IsDBNull(res), "0", res.ToString())
                         End Function

            For Each pnl As Control In PanelStatsContainer.Controls
                For Each subPnl As Control In pnl.Controls
                    If TypeOf subPnl Is Panel AndAlso subPnl.Dock = DockStyle.Fill Then
                        If subPnl.Controls.ContainsKey("lblTotal") Then subPnl.Controls("lblTotal").Text = Hitung("SELECT COUNT(*) FROM tugas")
                        If subPnl.Controls.ContainsKey("lblProses") Then subPnl.Controls("lblProses").Text = Hitung("SELECT COUNT(*) FROM tugas WHERE status='Proses'")
                        If subPnl.Controls.ContainsKey("lblSelesai") Then subPnl.Controls("lblSelesai").Text = Hitung("SELECT COUNT(*) FROM tugas WHERE status='Selesai'")
                    End If
                Next
            Next
        Catch
        End Try
    End Sub

    Sub TampilTugasTerbaru()
        Try
            ModuleKoneksi.Koneksi()
            Dim da As New MySqlDataAdapter("SELECT nama_tugas as 'Nama Tugas', deadline as 'Deadline', status as 'Status' FROM tugas ORDER BY id DESC LIMIT 5", ModuleKoneksi.conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvRecent.DataSource = dt
        Catch
        End Try
    End Sub

    Private Sub dgvRecent_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If dgvRecent.Columns(e.ColumnIndex).Name = "Status" AndAlso e.Value IsNot Nothing Then
            Dim s As String = e.Value.ToString()
            If s = "Selesai" Then
                e.CellStyle.BackColor = Color.FromArgb(209, 231, 221)
                e.CellStyle.ForeColor = Color.Green
            ElseIf s = "Proses" Then
                e.CellStyle.BackColor = Color.FromArgb(255, 243, 205)
                e.CellStyle.ForeColor = Color.FromArgb(150, 100, 0)
            End If
        End If
    End Sub

End Class