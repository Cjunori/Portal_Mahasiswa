Imports MySqlConnector

Public Class updateMahasiswa
    Private Sub simpanBtn_Click(
    sender As Object,
    e As EventArgs
) Handles simpanBtn.Click

        Try

            KoneksiDB()

            Dim query As String =
            "UPDATE mahasiswa
             SET nama = @nama,
             program_studi = @program_studi
             WHERE nim = @nim"

            Using cmd As New MySqlCommand(query, conn)

                cmd.Parameters.AddWithValue("@nim", nimTxt.Text)
                cmd.Parameters.AddWithValue("@nama", namaTxt.Text)
                cmd.Parameters.AddWithValue("@program_studi", prodiBox.Text)

                cmd.ExecuteNonQuery()

            End Using

            MessageBox.Show("Data mahasiswa berhasil diperbarui!")

            Me.Close()

        Catch ex As Exception

            MessageBox.Show("Gagal memperbarui data: " & ex.Message)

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