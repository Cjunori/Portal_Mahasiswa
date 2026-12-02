Imports MySqlConnector

Public Class createMahasiswa

    Private Sub simpanBtn_Click(
        sender As Object,
        e As EventArgs
    ) Handles simpanBtn.Click
        Try

            KoneksiDB()

            Dim query =
                "INSERT INTO mahasiswa (nim, nama, program_studi)
                 VALUES (@nim, @nama, @program_studi)"

            Using cmd As New MySqlCommand(query, conn)

                cmd.Parameters.AddWithValue("@nim", nimTxt.Text)
                cmd.Parameters.AddWithValue("@nama", namaTxt.Text)
                cmd.Parameters.AddWithValue("@program_studi", prodiBox.Text)

                cmd.ExecuteNonQuery()

            End Using

            MessageBox.Show("Mahasiswa berhasil ditambahkan!")

            Hide()

            Dim form As New dataMahasiswa
            form.ShowDialog()

            Close()

        Catch ex As Exception

            MessageBox.Show("Gagal menambahkan data: " & ex.Message)

        Finally

            If conn IsNot Nothing AndAlso
               conn.State = ConnectionState.Open Then

                conn.Close()

            End If

        End Try

    End Sub
    Private Sub kembaliBtn_Click(sender As Object, e As EventArgs) Handles kembaliBtn.Click
        Me.Close()
    End Sub
End Class

