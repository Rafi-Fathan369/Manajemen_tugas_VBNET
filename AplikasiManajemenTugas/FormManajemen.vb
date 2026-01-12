Imports System.Drawing.Drawing2D
Imports MySql.Data.MySqlClient
Imports System.IO

Public Class FormManajemen

    '--- PONDASI GRID UTAMA ---
    Private MainGrid As New TableLayoutPanel

    '--- KOMPONEN UI ---
    Private PanelSidebar As New Panel
    Private PanelContent As New Panel
    Private PanelInput As New Panel
    Private PanelTabelHeader As New Panel
    Private PanelStats As New Panel

    'Input Fields
    Private WithEvents txtNama As New TextBox
    Private WithEvents txtDeskripsi As New TextBox
    Private WithEvents dtDeadline As New DateTimePicker
    Private WithEvents cbStatus As New ComboBox
    Private WithEvents txtCari As New TextBox

    'Tombol-Tombol
    Private WithEvents btnSimpan As New Button
    Private WithEvents btnEdit As New Button
    Private WithEvents btnHapus As New Button
    Private WithEvents btnReset As New Button
    Private WithEvents btnExport As New Button
    Private WithEvents btnDashboard As New Button
    Private WithEvents btnTugas As New Button
    Private WithEvents btnLaporan As New Button

    'Filter Status Pills
    Private WithEvents btnFilterSemua As New Button
    Private WithEvents btnFilterBelum As New Button
    Private WithEvents btnFilterProses As New Button
    Private WithEvents btnFilterSelesai As New Button

    'Tabel Data
    Private WithEvents dgvData As New DataGridView

    'Stats Labels
    Private lblTotalTugas As New Label
    Private lblBelumSelesai As New Label
    Private lblProses As New Label
    Private lblSelesai As New Label

    Private idTugasPilih As Integer = 0

    '===================================================
    ' 1. SETUP AWAL
    '===================================================
    Private Sub FormManajemen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
        Me.WindowState = FormWindowState.Maximized
        Me.Font = New Font("Segoe UI", 10)
        Me.AutoScaleMode = AutoScaleMode.Dpi

        BuatLayoutGrid()

        cbStatus.Items.AddRange({"Belum Dikerjakan", "Proses", "Selesai"})
        ResetForm()
        TampilData()
        UpdateStatistik()
    End Sub

    '===================================================
    ' 2. DESAIN LAYOUT (MODERN & ENHANCED)
    '===================================================
    Sub BuatLayoutGrid()
        'Grid Utama
        MainGrid.Dock = DockStyle.Fill
        MainGrid.ColumnCount = 2
        MainGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 280))
        MainGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Me.Controls.Add(MainGrid)

        '--- A. SIDEBAR ---
        PanelSidebar.Dock = DockStyle.Fill
        PanelSidebar.BackColor = Color.FromArgb(30, 30, 45)
        MainGrid.Controls.Add(PanelSidebar, 0, 0)

        'Logo Area
        Dim pnlLogo As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 140,
            .BackColor = Color.FromArgb(25, 25, 35),
            .Padding = New Padding(0, 20, 0, 0)
        }
        PanelSidebar.Controls.Add(pnlLogo)

        Dim lblLogo As New Label With {
            .Text = "STUDENT" & vbCrLf & "APP",
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 22, FontStyle.Bold),
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.TopCenter
        }
        pnlLogo.Controls.Add(lblLogo)

        'Menu Navigasi
        BuatTombolMenu(btnDashboard, "  DASHBOARD", False)
        BuatTombolMenu(btnTugas, "  KELOLA TUGAS", True)
        BuatTombolMenu(btnLaporan, "  LAPORAN", False)

        '--- B. KONTEN AREA ---
        PanelContent.Dock = DockStyle.Fill
        PanelContent.BackColor = Color.FromArgb(242, 247, 255)
        PanelContent.Padding = New Padding(30)
        MainGrid.Controls.Add(PanelContent, 1, 0)

        '1. HEADER JUDUL
        Dim pnlHeader As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 80
        }
        PanelContent.Controls.Add(pnlHeader)

        Dim lblJudul As New Label With {
            .Text = "Kelola Tugas & Jurnal",
            .Font = New Font("Segoe UI", 28, FontStyle.Bold),
            .ForeColor = Color.FromArgb(40, 40, 60),
            .Dock = DockStyle.Fill
        }
        pnlHeader.Controls.Add(lblJudul)

        '2. PANEL STATISTIK
        BuatPanelStatistik()

        '3. PANEL INPUT
        PanelInput.Dock = DockStyle.Top
        PanelInput.Height = 240
        PanelInput.BackColor = Color.White
        PanelInput.Padding = New Padding(25)
        PanelContent.Controls.Add(PanelInput)
        PanelInput.BringToFront()
        AddHandler PanelInput.Paint, AddressOf PanelWithShadow_Paint

        '--- INPUT FIELDS ---
        BikinInput(PanelInput, "📝 Nama Tugas", txtNama, 20, 20, 380)
        BikinInput(PanelInput, "📄 Deskripsi", txtDeskripsi, 20, 90, 380)

        BikinInput(PanelInput, "📅 Deadline", Nothing, 420, 20, 270)
        dtDeadline.Location = New Point(420, 50)
        dtDeadline.Size = New Size(270, 30)
        dtDeadline.Format = DateTimePickerFormat.Short
        dtDeadline.Font = New Font("Segoe UI", 10)
        PanelInput.Controls.Add(dtDeadline)

        BikinInput(PanelInput, "⚡ Status", Nothing, 420, 90, 270)
        cbStatus.Location = New Point(420, 120)
        cbStatus.Size = New Size(270, 30)
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cbStatus.Font = New Font("Segoe UI", 10)
        PanelInput.Controls.Add(cbStatus)

        '--- TOMBOL AKSI ---
        Dim yBtn As Integer = 170
        BikinTombolModern(btnReset, "🔄 RESET", Color.FromArgb(100, 116, 139), 20, yBtn, 110)
        BikinTombolModern(btnExport, "📊 EXPORT", Color.FromArgb(16, 185, 129), 140, yBtn, 110)

        BikinTombolModern(btnHapus, "🗑️ HAPUS", Color.FromArgb(239, 68, 68), PanelInput.Width - 390, yBtn, 110, True)
        BikinTombolModern(btnEdit, "✏️ UPDATE", Color.FromArgb(245, 158, 11), PanelInput.Width - 270, yBtn, 120, True)
        BikinTombolModern(btnSimpan, "💾 SIMPAN", Color.FromArgb(59, 130, 246), PanelInput.Width - 140, yBtn, 120, True)

        '4. PANEL FILTER & SEARCH
        PanelTabelHeader.Dock = DockStyle.Top
        PanelTabelHeader.Height = 80
        PanelTabelHeader.BackColor = Color.Transparent
        PanelContent.Controls.Add(PanelTabelHeader)
        PanelTabelHeader.BringToFront()

        Dim lblTabel As New Label With {
            .Text = "📊 Daftar Tugas",
            .Font = New Font("Segoe UI", 16, FontStyle.Bold),
            .ForeColor = Color.FromArgb(51, 65, 85),
            .Location = New Point(0, 15),
            .AutoSize = True
        }
        PanelTabelHeader.Controls.Add(lblTabel)

        'Filter Pills
        Dim xFilter As Integer = 0
        Dim yFilter As Integer = 45
        BikinFilterPill(btnFilterSemua, "Semua", xFilter, yFilter)
        BikinFilterPill(btnFilterBelum, "Belum Dikerjakan", xFilter + 100, yFilter)
        BikinFilterPill(btnFilterProses, "Proses", xFilter + 250, yFilter)
        BikinFilterPill(btnFilterSelesai, "Selesai", xFilter + 350, yFilter)

        'Search Box
        txtCari.Size = New Size(280, 35)
        txtCari.Location = New Point(PanelContent.Width - 330, 40)
        txtCari.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtCari.PlaceholderText = "🔍 Cari tugas..."
        txtCari.Font = New Font("Segoe UI", 11)
        PanelTabelHeader.Controls.Add(txtCari)

        '5. TABEL DATA
        dgvData.Dock = DockStyle.Fill
        dgvData.BackgroundColor = Color.White
        dgvData.BorderStyle = BorderStyle.None
        dgvData.EnableHeadersVisualStyles = False
        dgvData.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252)
        dgvData.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black
        dgvData.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvData.ColumnHeadersDefaultCellStyle.Padding = New Padding(5)
        dgvData.ColumnHeadersHeight = 50
        dgvData.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 230, 255)
        dgvData.DefaultCellStyle.SelectionForeColor = Color.Black
        dgvData.DefaultCellStyle.Font = New Font("Segoe UI", 10)
        dgvData.RowTemplate.Height = 40
        dgvData.ReadOnly = True
        dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvData.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        PanelContent.Controls.Add(dgvData)
        dgvData.BringToFront()
    End Sub

    '--- PANEL STATISTIK ---
    Sub BuatPanelStatistik()
        PanelStats.Dock = DockStyle.Top
        PanelStats.Height = 120
        PanelStats.Padding = New Padding(0, 0, 0, 15)
        PanelContent.Controls.Add(PanelStats)
        PanelStats.BringToFront()

        Dim statWidth As Integer = 200
        Dim statGap As Integer = 20

        BikinKartuStat(lblTotalTugas, "Total Tugas", "0", Color.FromArgb(59, 130, 246), 0)
        BikinKartuStat(lblBelumSelesai, "Belum Dikerjakan", "0", Color.FromArgb(239, 68, 68), statWidth + statGap)
        BikinKartuStat(lblProses, "Sedang Proses", "0", Color.FromArgb(245, 158, 11), (statWidth + statGap) * 2)
        BikinKartuStat(lblSelesai, "Selesai", "0", Color.FromArgb(34, 197, 94), (statWidth + statGap) * 3)
    End Sub

    Sub BikinKartuStat(lbl As Label, judul As String, nilai As String, warna As Color, x As Integer)
        Dim pnl As New Panel With {
            .Size = New Size(200, 90),
            .Location = New Point(x, 0),
            .BackColor = Color.White
        }
        AddHandler pnl.Paint, AddressOf PanelWithShadow_Paint
        PanelStats.Controls.Add(pnl)

        Dim lblJudul As New Label With {
            .Text = judul,
            .ForeColor = Color.Gray,
            .Font = New Font("Segoe UI", 9),
            .Location = New Point(15, 15),
            .AutoSize = True
        }
        pnl.Controls.Add(lblJudul)

        lbl.Text = nilai
        lbl.ForeColor = warna
        lbl.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lbl.Location = New Point(15, 35)
        lbl.AutoSize = True
        pnl.Controls.Add(lbl)
    End Sub

    '--- TOMBOL MENU SIDEBAR ---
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

    '--- HELPER FUNCTIONS ---
    Sub BikinInput(wadah As Panel, txtLbl As String, txt As TextBox, x As Integer, y As Integer, w As Integer)
        Dim l As New Label With {
            .Text = txtLbl,
            .Location = New Point(x, y),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(71, 85, 105),
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        }
        wadah.Controls.Add(l)

        If txt IsNot Nothing Then
            txt.Location = New Point(x, y + 28)
            txt.Size = New Size(w, 32)
            txt.Font = New Font("Segoe UI", 10)
            wadah.Controls.Add(txt)
        End If
    End Sub

    Sub BikinTombolModern(btn As Button, txt As String, warna As Color, x As Integer, y As Integer, w As Integer, Optional anchorRight As Boolean = False)
        btn.Text = txt
        btn.BackColor = warna
        btn.ForeColor = Color.White
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Size = New Size(w, 45)
        btn.Location = New Point(x, y)
        btn.Cursor = Cursors.Hand
        btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        If anchorRight Then
            btn.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        End If

        PanelInput.Controls.Add(btn)

        'Hover Effect
        AddHandler btn.MouseEnter, Sub(s, e)
                                       btn.BackColor = AdjustBrightness(warna, 0.2)
                                   End Sub
        AddHandler btn.MouseLeave, Sub(s, e)
                                       btn.BackColor = warna
                                   End Sub
    End Sub

    Sub BikinFilterPill(btn As Button, txt As String, x As Integer, y As Integer)
        btn.Text = txt
        btn.Size = New Size(If(txt = "Semua", 90, 140), 32)
        btn.Location = New Point(x, y)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 1
        btn.FlatAppearance.BorderColor = Color.LightGray
        btn.BackColor = Color.White
        btn.ForeColor = Color.Gray
        btn.Cursor = Cursors.Hand
        btn.Font = New Font("Segoe UI", 9)
        PanelTabelHeader.Controls.Add(btn)
    End Sub

    '--- SHADOW EFFECT ---
    Private Sub PanelWithShadow_Paint(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = CType(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Using shadowBrush As New SolidBrush(Color.FromArgb(20, 0, 0, 0))
            e.Graphics.FillRectangle(shadowBrush, New Rectangle(3, 3, pnl.Width - 1, pnl.Height - 1))
        End Using

        Using brush As New SolidBrush(pnl.BackColor)
            e.Graphics.FillRectangle(brush, New Rectangle(0, 0, pnl.Width - 3, pnl.Height - 3))
        End Using
    End Sub

    '--- COLOR HELPER ---
    Function AdjustBrightness(color As Color, factor As Single) As Color
        Dim r As Integer = Math.Min(255, CInt(color.R * (1 + factor)))
        Dim g As Integer = Math.Min(255, CInt(color.G * (1 + factor)))
        Dim b As Integer = Math.Min(255, CInt(color.B * (1 + factor)))
        Return Color.FromArgb(r, g, b)
    End Function

    '===================================================
    ' 3. LOGIKA CRUD & FITUR
    '===================================================
    Sub TampilData(Optional keyword As String = "", Optional filter As String = "")
        Try
            ModuleKoneksi.Koneksi()
            Dim q As String = "SELECT * FROM tugas WHERE 1=1"

            If keyword <> "" Then
                q &= " AND (nama_tugas LIKE @keyword OR deskripsi LIKE @keyword)"
            End If

            If filter <> "" Then
                q &= " AND status = @filter"
            End If

            cmd = New MySqlCommand(q, ModuleKoneksi.conn)
            If keyword <> "" Then cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
            If filter <> "" Then cmd.Parameters.AddWithValue("@filter", filter)

            da = New MySqlDataAdapter(cmd)
            dt = New DataTable
            da.Fill(dt)
            dgvData.DataSource = dt

            If dgvData.Columns.Contains("id") Then dgvData.Columns("id").Visible = False
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            UpdateStatistik()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Sub UpdateStatistik()
        Try
            ModuleKoneksi.Koneksi()

            'Total
            Dim cmdTotal As New MySqlCommand("SELECT COUNT(*) FROM tugas", ModuleKoneksi.conn)
            lblTotalTugas.Text = cmdTotal.ExecuteScalar().ToString()

            'Belum
            Dim cmdBelum As New MySqlCommand("SELECT COUNT(*) FROM tugas WHERE status='Belum Dikerjakan'", ModuleKoneksi.conn)
            lblBelumSelesai.Text = cmdBelum.ExecuteScalar().ToString()

            'Proses
            Dim cmdProses As New MySqlCommand("SELECT COUNT(*) FROM tugas WHERE status='Proses'", ModuleKoneksi.conn)
            lblProses.Text = cmdProses.ExecuteScalar().ToString()

            'Selesai
            Dim cmdSelesai As New MySqlCommand("SELECT COUNT(*) FROM tugas WHERE status='Selesai'", ModuleKoneksi.conn)
            lblSelesai.Text = cmdSelesai.ExecuteScalar().ToString()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtNama.Text.Trim() = "" Or cbStatus.Text = "" Then
            ShowToast("Nama dan Status wajib diisi!", Color.FromArgb(239, 68, 68))
            Exit Sub
        End If

        Try
            ModuleKoneksi.Koneksi()
            Dim q As String = "INSERT INTO tugas (nama_tugas, deskripsi, deadline, status) VALUES (@n, @d, @dl, @s)"
            cmd = New MySqlCommand(q, ModuleKoneksi.conn)
            cmd.Parameters.AddWithValue("@n", txtNama.Text)
            cmd.Parameters.AddWithValue("@d", txtDeskripsi.Text)
            cmd.Parameters.AddWithValue("@dl", dtDeadline.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@s", cbStatus.Text)
            cmd.ExecuteNonQuery()

            ShowToast("✅ Berhasil Disimpan!", Color.FromArgb(34, 197, 94))
            ResetForm()
            TampilData()
        Catch ex As Exception
            ShowToast("Error: " & ex.Message, Color.FromArgb(239, 68, 68))
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If idTugasPilih = 0 Then
            ShowToast("Pilih data terlebih dahulu!", Color.FromArgb(245, 158, 11))
            Exit Sub
        End If

        Try
            ModuleKoneksi.Koneksi()
            Dim q As String = "UPDATE tugas SET nama_tugas=@n, deskripsi=@d, deadline=@dl, status=@s WHERE id=@id"
            cmd = New MySqlCommand(q, ModuleKoneksi.conn)
            cmd.Parameters.AddWithValue("@n", txtNama.Text)
            cmd.Parameters.AddWithValue("@d", txtDeskripsi.Text)
            cmd.Parameters.AddWithValue("@dl", dtDeadline.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@s", cbStatus.Text)
            cmd.Parameters.AddWithValue("@id", idTugasPilih)
            cmd.ExecuteNonQuery()

            ShowToast("✅ Berhasil Diupdate!", Color.FromArgb(34, 197, 94))
            ResetForm()
            TampilData()
        Catch ex As Exception
            ShowToast("Error: " & ex.Message, Color.FromArgb(239, 68, 68))
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If idTugasPilih = 0 Then
            ShowToast("Pilih data terlebih dahulu!", Color.FromArgb(245, 158, 11))
            Exit Sub
        End If

        If MessageBox.Show("Yakin hapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                ModuleKoneksi.Koneksi()
                Dim c As New MySqlCommand("DELETE FROM tugas WHERE id=@id", ModuleKoneksi.conn)
                c.Parameters.AddWithValue("@id", idTugasPilih)
                c.ExecuteNonQuery()

                ShowToast("✅ Berhasil Dihapus!", Color.FromArgb(34, 197, 94))
                ResetForm()
                TampilData()
            Catch ex As Exception
                ShowToast("Error: " & ex.Message, Color.FromArgb(239, 68, 68))
            End Try
        End If
    End Sub

    '--- TOAST NOTIFICATION ---
    Sub ShowToast(msg As String, warna As Color)
        Dim toast As New Form With {
            .FormBorderStyle = FormBorderStyle.None,
            .StartPosition = FormStartPosition.Manual,
            .Size = New Size(350, 60),
            .BackColor = warna,
            .ShowInTaskbar = False,
            .TopMost = True
        }

        Dim lbl As New Label With {
            .Text = msg,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        toast.Controls.Add(lbl)

        toast.Location = New Point(Me.Right - 380, Me.Top + 30)
        toast.Show()

        Dim timer As New Timer With {.Interval = 2000}
        AddHandler timer.Tick, Sub()
                                   toast.Close()
                                   timer.Stop()
                               End Sub
        timer.Start()
    End Sub

    '--- CELL CLICK ---
    Private Sub dgvData_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvData.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvData.Rows(e.RowIndex)
            If row.IsNewRow Then Exit Sub
            If IsDBNull(row.Cells("id").Value) OrElse row.Cells("id").Value Is Nothing Then Exit Sub

            idTugasPilih = Convert.ToInt32(row.Cells("id").Value)
            txtNama.Text = row.Cells("nama_tugas").Value.ToString()
            txtDeskripsi.Text = If(IsDBNull(row.Cells("deskripsi").Value), "", row.Cells("deskripsi").Value.ToString())

            Try
                dtDeadline.Value = Convert.ToDateTime(row.Cells("deadline").Value)
            Catch
                dtDeadline.Value = Date.Now
            End Try

            cbStatus.Text = row.Cells("status").Value.ToString()

            btnSimpan.Enabled = False
            btnEdit.Enabled = True
            btnHapus.Enabled = True
        End If
    End Sub

    '--- CELL FORMATTING ---
    Private Sub dgvData_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvData.CellFormatting
        If dgvData.Columns(e.ColumnIndex).Name = "status" AndAlso e.Value IsNot Nothing Then
            Dim s As String = e.Value.ToString()
            Select Case s
                Case "Selesai"
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231)
                    e.CellStyle.ForeColor = Color.FromArgb(22, 163, 74)
                    e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
                Case "Proses"
                    e.CellStyle.BackColor = Color.FromArgb(254, 249, 195)
                    e.CellStyle.ForeColor = Color.FromArgb(161, 98, 7)
                    e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
                Case "Belum Dikerjakan"
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226)
                    e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38)
                    e.CellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            End Select
        End If
    End Sub

    '--- FILTER PILLS ---
    Private Sub btnFilterSemua_Click(sender As Object, e As EventArgs) Handles btnFilterSemua.Click
        TampilData(txtCari.Text, "")
        ResetFilterPills()
        btnFilterSemua.BackColor = Color.FromArgb(59, 130, 246)
        btnFilterSemua.ForeColor = Color.White
    End Sub

    Private Sub btnFilterBelum_Click(sender As Object, e As EventArgs) Handles btnFilterBelum.Click
        TampilData(txtCari.Text, "Belum Dikerjakan")
        ResetFilterPills()
        btnFilterBelum.BackColor = Color.FromArgb(239, 68, 68)
        btnFilterBelum.ForeColor = Color.White
    End Sub

    Private Sub btnFilterProses_Click(sender As Object, e As EventArgs) Handles btnFilterProses.Click
        TampilData(txtCari.Text, "Proses")
        ResetFilterPills()
        btnFilterProses.BackColor = Color.FromArgb(245, 158, 11)
        btnFilterProses.ForeColor = Color.White
    End Sub

    Private Sub btnFilterSelesai_Click(sender As Object, e As EventArgs) Handles btnFilterSelesai.Click
        TampilData(txtCari.Text, "Selesai")
        ResetFilterPills()
        btnFilterSelesai.BackColor = Color.FromArgb(34, 197, 94)
        btnFilterSelesai.ForeColor = Color.White
    End Sub

    Sub ResetFilterPills()
        btnFilterSemua.BackColor = Color.White
        btnFilterSemua.ForeColor = Color.Gray
        btnFilterBelum.BackColor = Color.White
        btnFilterBelum.ForeColor = Color.Gray
        btnFilterProses.BackColor = Color.White
        btnFilterProses.ForeColor = Color.Gray
        btnFilterSelesai.BackColor = Color.White
        btnFilterSelesai.ForeColor = Color.Gray
    End Sub

    '--- EXPORT EXCEL ---
    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            Dim sb As New System.Text.StringBuilder()
            Dim headers As New List(Of String)

            For Each col As DataGridViewColumn In dgvData.Columns
                If col.Visible Then headers.Add(col.HeaderText)
            Next
            sb.AppendLine(String.Join(",", headers))

            For Each row As DataGridViewRow In dgvData.Rows
                If Not row.IsNewRow Then
                    Dim cells As New List(Of String)
                    For Each cell As DataGridViewCell In row.Cells
                        If dgvData.Columns(cell.ColumnIndex).Visible Then
                            cells.Add("""" & If(cell.Value Is Nothing, "", cell.Value.ToString().Replace("""", """""")) & """")
                        End If
                    Next
                    sb.AppendLine(String.Join(",", cells))
                End If
            Next

            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "CSV File (*.csv)|*.csv|Excel File (*.xls)|*.xls"
            saveDialog.FileName = "DataTugas_" & DateTime.Now.ToString("yyyyMMdd_HHmmss")

            If saveDialog.ShowDialog() = DialogResult.OK Then
                File.WriteAllText(saveDialog.FileName, sb.ToString())
                ShowToast("📊 Export berhasil!", Color.FromArgb(16, 185, 129))
            End If
        Catch ex As Exception
            ShowToast("Error Export: " & ex.Message, Color.FromArgb(239, 68, 68))
        End Try
    End Sub

    '--- RESET FORM ---
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    Sub ResetForm()
        txtNama.Clear()
        txtDeskripsi.Clear()
        dtDeadline.Value = Date.Now
        cbStatus.SelectedIndex = -1
        idTugasPilih = 0
        txtNama.Focus()

        btnSimpan.Enabled = True
        btnEdit.Enabled = False
        btnHapus.Enabled = False
    End Sub

    '--- SEARCH ---
    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        TampilData(txtCari.Text)
        ResetFilterPills()
        btnFilterSemua.BackColor = Color.FromArgb(59, 130, 246)
        btnFilterSemua.ForeColor = Color.White
    End Sub

    '--- NAVIGASI MENU ---
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        FormMenu.Show()
        Me.Hide()
    End Sub

    Private Sub btnTugas_Click(sender As Object, e As EventArgs) Handles btnTugas.Click
        TampilData()
        UpdateStatistik()
    End Sub

    Private Sub btnLaporan_Click(sender As Object, e As EventArgs) Handles btnLaporan.Click
        FormLaporan.Show()
        Me.Hide()
    End Sub

End Class