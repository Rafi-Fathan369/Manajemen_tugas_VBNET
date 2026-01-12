Imports System.Drawing.Drawing2D
Imports MySql.Data.MySqlClient

Public Class FormLaporan

    '===========================================================
    ' DEKLARASI GLOBAL
    '===========================================================
    Private MainGrid As New TableLayoutPanel
    Private PanelSidebar As New Panel
    Private PanelContent As New Panel
    Private PanelHeader As New Panel
    Private PanelFilterContainer As New Panel
    Private PanelTabelContainer As New Panel
    Private PanelStatsLaporan As New FlowLayoutPanel

    'Navigasi
    Private btnNavDashboard As New Button
    Private btnNavTugas As New Button
    Private btnNavLaporan As New Button
    Private btnNavLogout As New Button

    'Filter
    Private cmbFilter As New ComboBox
    Private dtpTanggalMulai As New DateTimePicker
    Private dtpTanggalAkhir As New DateTimePicker
    Private btnTampilkan As New Button
    Private btnExport As New Button
    Private btnCetak As New Button

    'Data
    Private dgvLaporan As New DataGridView

    '===========================================================
    ' INITIALIZATION
    '===========================================================
    Private Sub FormLaporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
        Me.WindowState = FormWindowState.Maximized
        Me.Font = New Font("Segoe UI", 10)
        Me.DoubleBuffered = True
        Me.AutoScaleMode = AutoScaleMode.Dpi

        BuatLayoutLaporan()
        MuatDataLaporan()

        'Event Handlers
        AddHandler btnNavDashboard.Click, AddressOf btnNavDashboard_Click
        AddHandler btnNavTugas.Click, AddressOf btnNavTugas_Click
        AddHandler btnNavLaporan.Click, AddressOf btnNavLaporan_Click
        AddHandler btnNavLogout.Click, AddressOf btnNavLogout_Click
        AddHandler btnTampilkan.Click, AddressOf btnTampilkan_Click
        AddHandler btnExport.Click, AddressOf btnExport_Click
        AddHandler btnCetak.Click, AddressOf btnCetak_Click
    End Sub

    '===========================================================
    ' DESAIN LAYOUT
    '===========================================================
    Sub BuatLayoutLaporan()
        'A. Grid Utama
        MainGrid.Dock = DockStyle.Fill
        MainGrid.ColumnCount = 2
        MainGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 280))
        MainGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Me.Controls.Add(MainGrid)

        '--- SIDEBAR ---
        PanelSidebar.Dock = DockStyle.Fill
        PanelSidebar.BackColor = Color.FromArgb(30, 30, 45)
        MainGrid.Controls.Add(PanelSidebar, 0, 0)

        'Header Sidebar
        Dim pnlBrand As New Panel
        pnlBrand.Dock = DockStyle.Top
        pnlBrand.Height = 140
        pnlBrand.BackColor = Color.FromArgb(25, 25, 35)
        pnlBrand.Padding = New Padding(0, 20, 0, 0)

        Dim lblBrand As New Label
        lblBrand.Text = "STUDENT" & vbCrLf & "APP"
        lblBrand.ForeColor = Color.White
        lblBrand.Font = New Font("Segoe UI", 22, FontStyle.Bold)
        lblBrand.Dock = DockStyle.Fill
        lblBrand.TextAlign = ContentAlignment.TopCenter
        pnlBrand.Controls.Add(lblBrand)
        PanelSidebar.Controls.Add(pnlBrand)

        'Menu Items
        BuatTombolMenu(btnNavDashboard, "  DASHBOARD", False)
        BuatTombolMenu(btnNavTugas, "  KELOLA TUGAS", False)
        BuatTombolMenu(btnNavLaporan, "  LAPORAN", True)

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

        '--- HEADER ---
        PanelHeader.Dock = DockStyle.Top
        PanelHeader.Height = 90
        PanelHeader.BackColor = Color.Transparent
        PanelContent.Controls.Add(PanelHeader)

        Dim lblJudul As New Label
        lblJudul.Text = "Laporan Tugas"
        lblJudul.Font = New Font("Segoe UI", 28, FontStyle.Bold)
        lblJudul.ForeColor = Color.FromArgb(40, 40, 60)
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(0, 10)
        PanelHeader.Controls.Add(lblJudul)

        Dim lblSubJudul As New Label
        lblSubJudul.Text = "Lihat dan analisa data tugas Anda"
        lblSubJudul.Font = New Font("Segoe UI", 12)
        lblSubJudul.ForeColor = Color.Gray
        lblSubJudul.AutoSize = True
        lblSubJudul.Location = New Point(5, 55)
        PanelHeader.Controls.Add(lblSubJudul)

        '--- STATISTIK LAPORAN ---
        PanelStatsLaporan.Dock = DockStyle.Top
        PanelStatsLaporan.Height = 170
        PanelStatsLaporan.BackColor = Color.Transparent
        PanelStatsLaporan.Padding = New Padding(0, 15, 0, 0)
        PanelContent.Controls.Add(PanelStatsLaporan)
        PanelStatsLaporan.BringToFront()

        BuatKartuLaporan("Total Ditampilkan", "0", Color.FromArgb(78, 115, 223), "lblTotalTampil", "📋")
        BuatKartuLaporan("Proses", "0", Color.FromArgb(246, 194, 62), "lblProsesLaporan", "⏳")
        BuatKartuLaporan("Selesai", "0", Color.FromArgb(28, 200, 138), "lblSelesaiLaporan", "✅")

        '--- PANEL FILTER ---
        PanelFilterContainer.Dock = DockStyle.Top
        PanelFilterContainer.Height = 100
        PanelFilterContainer.BackColor = Color.White
        PanelFilterContainer.Padding = New Padding(20)
        PanelContent.Controls.Add(PanelFilterContainer)
        PanelFilterContainer.BringToFront()

        Dim lblFilter As New Label
        lblFilter.Text = "Filter Laporan:"
        lblFilter.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblFilter.ForeColor = Color.FromArgb(60, 60, 80)
        lblFilter.AutoSize = True
        lblFilter.Location = New Point(5, 12)
        PanelFilterContainer.Controls.Add(lblFilter)

        'ComboBox Filter
        cmbFilter.Location = New Point(5, 40)
        cmbFilter.Width = 200
        cmbFilter.Font = New Font("Segoe UI", 10)
        cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilter.Items.AddRange({"Semua Status", "Belum Dikerjakan", "Proses", "Selesai", "Filter Tanggal"})
        cmbFilter.SelectedIndex = 0
        PanelFilterContainer.Controls.Add(cmbFilter)

        'Tanggal Mulai
        Dim lblTglMulai As New Label
        lblTglMulai.Text = "Dari:"
        lblTglMulai.AutoSize = True
        lblTglMulai.Location = New Point(220, 15)
        lblTglMulai.Font = New Font("Segoe UI", 9)
        PanelFilterContainer.Controls.Add(lblTglMulai)

        dtpTanggalMulai.Location = New Point(220, 40)
        dtpTanggalMulai.Width = 180
        dtpTanggalMulai.Format = DateTimePickerFormat.Short
        PanelFilterContainer.Controls.Add(dtpTanggalMulai)

        'Tanggal Akhir
        Dim lblTglAkhir As New Label
        lblTglAkhir.Text = "Sampai:"
        lblTglAkhir.AutoSize = True
        lblTglAkhir.Location = New Point(415, 15)
        lblTglAkhir.Font = New Font("Segoe UI", 9)
        PanelFilterContainer.Controls.Add(lblTglAkhir)

        dtpTanggalAkhir.Location = New Point(415, 40)
        dtpTanggalAkhir.Width = 180
        dtpTanggalAkhir.Format = DateTimePickerFormat.Short
        PanelFilterContainer.Controls.Add(dtpTanggalAkhir)

        'Tombol Tampilkan
        btnTampilkan.Text = "TAMPILKAN"
        btnTampilkan.Location = New Point(610, 38)
        btnTampilkan.Size = New Size(120, 30)
        btnTampilkan.BackColor = Color.FromArgb(78, 115, 223)
        btnTampilkan.ForeColor = Color.White
        btnTampilkan.FlatStyle = FlatStyle.Flat
        btnTampilkan.FlatAppearance.BorderSize = 0
        btnTampilkan.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnTampilkan.Cursor = Cursors.Hand
        PanelFilterContainer.Controls.Add(btnTampilkan)

        'Tombol Export
        btnExport.Text = "EXPORT CSV"
        btnExport.Location = New Point(745, 38)
        btnExport.Size = New Size(120, 30)
        btnExport.BackColor = Color.FromArgb(28, 200, 138)
        btnExport.ForeColor = Color.White
        btnExport.FlatStyle = FlatStyle.Flat
        btnExport.FlatAppearance.BorderSize = 0
        btnExport.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnExport.Cursor = Cursors.Hand
        PanelFilterContainer.Controls.Add(btnExport)

        'Tombol Cetak
        btnCetak.Text = "CETAK"
        btnCetak.Location = New Point(880, 38)
        btnCetak.Size = New Size(100, 30)
        btnCetak.BackColor = Color.FromArgb(102, 126, 234)
        btnCetak.ForeColor = Color.White
        btnCetak.FlatStyle = FlatStyle.Flat
        btnCetak.FlatAppearance.BorderSize = 0
        btnCetak.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnCetak.Cursor = Cursors.Hand
        PanelFilterContainer.Controls.Add(btnCetak)

        Dim pnlSpacer As New Panel
        pnlSpacer.Dock = DockStyle.Top
        pnlSpacer.Height = 20
        pnlSpacer.BackColor = Color.Transparent
        PanelContent.Controls.Add(pnlSpacer)
        pnlSpacer.BringToFront()

        '--- TABEL LAPORAN ---
        PanelTabelContainer.Dock = DockStyle.Fill
        PanelTabelContainer.BackColor = Color.White
        PanelTabelContainer.Padding = New Padding(1)
        PanelContent.Controls.Add(PanelTabelContainer)

        Dim lblTabelJudul As New Label
        lblTabelJudul.Text = "Data Laporan Tugas"
        lblTabelJudul.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblTabelJudul.ForeColor = Color.FromArgb(60, 60, 80)
        lblTabelJudul.Dock = DockStyle.Top
        lblTabelJudul.Height = 45
        lblTabelJudul.Padding = New Padding(15, 10, 0, 0)
        lblTabelJudul.BackColor = Color.White
        PanelTabelContainer.Controls.Add(lblTabelJudul)

        'DataGridView
        dgvLaporan.Dock = DockStyle.Fill
        dgvLaporan.BackgroundColor = Color.White
        dgvLaporan.BorderStyle = BorderStyle.None
        dgvLaporan.EnableHeadersVisualStyles = False
        dgvLaporan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252)
        dgvLaporan.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black
        dgvLaporan.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvLaporan.ColumnHeadersHeight = 50
        dgvLaporan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 230, 255)
        dgvLaporan.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvLaporan.RowTemplate.Height = 45
        dgvLaporan.RowHeadersVisible = False
        dgvLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvLaporan.ReadOnly = True
        AddHandler dgvLaporan.CellFormatting, AddressOf dgvLaporan_CellFormatting
        PanelTabelContainer.Controls.Add(dgvLaporan)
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

    Sub BuatKartuLaporan(judul As String, angka As String, warna As Color, namaLabel As String, ikon As String)
        Dim pnl As New Panel
        pnl.Size = New Size(320, 140)
        pnl.BackColor = Color.White
        pnl.Margin = New Padding(0, 0, 30, 0)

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

        Dim pnlKanan As New Panel
        pnlKanan.Dock = DockStyle.Fill
        pnlKanan.Padding = New Padding(15, 15, 0, 0)
        pnl.Controls.Add(pnlKanan)

        Dim lblAngka As New Label
        lblAngka.Text = angka
        lblAngka.Name = namaLabel
        lblAngka.Font = New Font("Segoe UI", 32, FontStyle.Bold)
        lblAngka.ForeColor = Color.FromArgb(40, 40, 60)
        lblAngka.Dock = DockStyle.Top
        lblAngka.Height = 65
        pnlKanan.Controls.Add(lblAngka)

        Dim lblJudul As New Label
        lblJudul.Text = judul.ToUpper()
        lblJudul.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblJudul.ForeColor = Color.Gray
        lblJudul.Dock = DockStyle.Top
        pnlKanan.Controls.Add(lblJudul)

        pnlKanan.BringToFront()
        PanelStatsLaporan.Controls.Add(pnl)
    End Sub

    '===========================================================
    ' LOGIKA LAPORAN
    '===========================================================
    Sub MuatDataLaporan()
        Try
            ModuleKoneksi.Koneksi()
            ' HANYA mengambil kolom yang ADA di database
            Dim query As String = "SELECT id as 'ID', nama_tugas as 'Nama Tugas', deskripsi as 'Deskripsi', deadline as 'Deadline', status as 'Status' FROM tugas ORDER BY id DESC"

            Dim da As New MySqlDataAdapter(query, ModuleKoneksi.conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvLaporan.DataSource = dt

            ' Sembunyikan kolom ID
            If dgvLaporan.Columns.Contains("ID") Then
                dgvLaporan.Columns("ID").Visible = False
            End If

            UpdateStatistikLaporan(dt)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub UpdateStatistikLaporan(dt As DataTable)
        Dim totalTampil As Integer = dt.Rows.Count
        Dim belum As Integer = 0
        Dim proses As Integer = 0
        Dim selesai As Integer = 0

        ' Hitung manual karena bisa ada status yang berbeda
        For Each row As DataRow In dt.Rows
            Dim status As String = row("Status").ToString()
            Select Case status
                Case "Belum Dikerjakan"
                    belum += 1
                Case "Proses"
                    proses += 1
                Case "Selesai"
                    selesai += 1
            End Select
        Next

        For Each pnl As Control In PanelStatsLaporan.Controls
            For Each subPnl As Control In pnl.Controls
                If TypeOf subPnl Is Panel AndAlso subPnl.Dock = DockStyle.Fill Then
                    If subPnl.Controls.ContainsKey("lblTotalTampil") Then subPnl.Controls("lblTotalTampil").Text = totalTampil.ToString()
                    If subPnl.Controls.ContainsKey("lblProsesLaporan") Then subPnl.Controls("lblProsesLaporan").Text = proses.ToString()
                    If subPnl.Controls.ContainsKey("lblSelesaiLaporan") Then subPnl.Controls("lblSelesaiLaporan").Text = selesai.ToString()
                End If
            Next
        Next
    End Sub

    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs)
        Try
            ModuleKoneksi.Koneksi()
            Dim query As String = "SELECT id as 'ID', nama_tugas as 'Nama Tugas', deskripsi as 'Deskripsi', deadline as 'Deadline', status as 'Status' FROM tugas WHERE 1=1"

            Select Case cmbFilter.SelectedIndex
                Case 1 'Belum Dikerjakan
                    query &= " AND status='Belum Dikerjakan'"
                Case 2 'Proses
                    query &= " AND status='Proses'"
                Case 3 'Selesai
                    query &= " AND status='Selesai'"
                Case 4 'Filter Tanggal
                    query &= " AND deadline BETWEEN '" & dtpTanggalMulai.Value.ToString("yyyy-MM-dd") & "' AND '" & dtpTanggalAkhir.Value.ToString("yyyy-MM-dd") & "'"
            End Select

            query &= " ORDER BY id DESC"

            Dim da As New MySqlDataAdapter(query, ModuleKoneksi.conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvLaporan.DataSource = dt

            ' Sembunyikan kolom ID
            If dgvLaporan.Columns.Contains("ID") Then
                dgvLaporan.Columns("ID").Visible = False
            End If

            UpdateStatistikLaporan(dt)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs)
        Try
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "CSV Files (*.csv)|*.csv"
            saveDialog.FileName = "Laporan_Tugas_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".csv"

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim csv As New System.Text.StringBuilder()

                'Header
                For i As Integer = 0 To dgvLaporan.Columns.Count - 1
                    If dgvLaporan.Columns(i).Visible Then
                        csv.Append(dgvLaporan.Columns(i).HeaderText & If(i < dgvLaporan.Columns.Count - 1, ",", ""))
                    End If
                Next
                csv.AppendLine()

                'Data
                For Each row As DataGridViewRow In dgvLaporan.Rows
                    If Not row.IsNewRow Then
                        Dim first As Boolean = True
                        For i As Integer = 0 To dgvLaporan.Columns.Count - 1
                            If dgvLaporan.Columns(i).Visible Then
                                If Not first Then csv.Append(",")
                                csv.Append("""" & If(row.Cells(i).Value Is Nothing, "", row.Cells(i).Value.ToString().Replace("""", """""")) & """")
                                first = False
                            End If
                        Next
                        csv.AppendLine()
                    End If
                Next

                System.IO.File.WriteAllText(saveDialog.FileName, csv.ToString())
                MessageBox.Show("Export berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Error export: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCetak_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Fitur cetak akan segera tersedia!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub dgvLaporan_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If dgvLaporan.Columns(e.ColumnIndex).Name = "Status" AndAlso e.Value IsNot Nothing Then
            Dim s As String = e.Value.ToString()
            Select Case s
                Case "Selesai"
                    e.CellStyle.BackColor = Color.FromArgb(209, 231, 221)
                    e.CellStyle.ForeColor = Color.Green
                    e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
                Case "Proses"
                    e.CellStyle.BackColor = Color.FromArgb(255, 243, 205)
                    e.CellStyle.ForeColor = Color.FromArgb(150, 100, 0)
                    e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
                Case "Belum Dikerjakan"
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226)
                    e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38)
                    e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            End Select
        End If
    End Sub

    '--- NAVIGASI ---
    Private Sub btnNavDashboard_Click(sender As Object, e As EventArgs)
        FormMenu.Show()
        Me.Hide()
    End Sub

    Private Sub btnNavTugas_Click(sender As Object, e As EventArgs)
        FormManajemen.Show()
        Me.Hide()
    End Sub

    Private Sub btnNavLaporan_Click(sender As Object, e As EventArgs)
        MuatDataLaporan()
    End Sub

    Private Sub btnNavLogout_Click(sender As Object, e As EventArgs)
        If MessageBox.Show("Keluar aplikasi?", "Konfirmasi", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Form1.Show()
            Me.Close()
        End If
    End Sub

End Class