Imports MySql.Data.MySqlClient

Module ModuleKoneksi

    Public conn As MySqlConnection
    Public da As MySqlDataAdapter
    Public dr As MySqlDataReader
    Public dt As DataTable
    Public cmd As MySqlCommand


    Public Sub Koneksi()
        Try

            Dim str As String = "Server = localhost;User Id=root;Password=;Database=db_tugas"
            conn = New MySqlConnection(str)


            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal Konek: " & ex.Message)
        End Try
    End Sub
End Module