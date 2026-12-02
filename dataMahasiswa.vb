Imports MySqlConnector


Public Class dataMahasiswa

    Private Sub dataMahasiswa_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        TampilData()

    End Sub

    Sub TampilData()

        Try
            KoneksiDB()

            Dim query As String =
                "SELECT nim, nama, program_studi FROM mahasiswa"

            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()

            adapter.Fill(dt)

            dgvMahasiswa.DataSource = dt

            ' Menghapus kolom aksi sebelumnya
            If dgvMahasiswa.Columns.Contains("View") Then
                dgvMahasiswa.Columns.Remove("View")
                dgvMahasiswa.Columns.Remove("Edit")
                dgvMahasiswa.Columns.Remove("Delete")
            End If

            ' Tombol View
            Dim btnView As New DataGridViewButtonColumn()
            btnView.Name = "View"
            btnView.HeaderText = "View"
            btnView.Text = "View"
            btnView.UseColumnTextForButtonValue = True
            dgvMahasiswa.Columns.Add(btnView)

            ' Tombol Edit
            Dim btnEdit As New DataGridViewButtonColumn()
            btnEdit.Name = "Edit"
            btnEdit.HeaderText = "Edit"
            btnEdit.Text = "Edit"
            btnEdit.UseColumnTextForButtonValue = True
            dgvMahasiswa.Columns.Add(btnEdit)

            ' Tombol Delete
            Dim btnDelete As New DataGridViewButtonColumn()
            btnDelete.Name = "Delete"
            btnDelete.HeaderText = "Delete"
            btnDelete.Text = "Delete"
            btnDelete.UseColumnTextForButtonValue = True
            dgvMahasiswa.Columns.Add(btnDelete)

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            If conn IsNot Nothing AndAlso
               conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try

    End Sub
    Private Sub dgvMahasiswa_CellContentClick(
    sender As Object,
    e As DataGridViewCellEventArgs
) Handles dgvMahasiswa.CellContentClick

        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim nim As String = dgvMahasiswa.Rows(e.RowIndex).Cells("nim").Value.ToString()
        Dim nama As String = dgvMahasiswa.Rows(e.RowIndex).Cells("nama").Value.ToString()
        Dim program_studi As String = dgvMahasiswa.Rows(e.RowIndex).Cells("program_studi").Value.ToString()

        Select Case dgvMahasiswa.Columns(e.ColumnIndex).Name

            Case "View"
                Dim frm As New viewMahasiswa()
                frm.nimTxt.Text = nim
                frm.namaTxt.Text = nama
                frm.prodiBox.Text = program_studi
                frm.ShowDialog()

            Case "Edit"
                Dim frm As New updateMahasiswa()
                frm.nimTxt.Text = nim
                frm.namaTxt.Text = nama
                frm.prodiBox.Text = program_studi
                frm.ShowDialog()

                TampilData()

            Case "Delete"
                If MessageBox.Show(
                "Yakin ingin menghapus data ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) = DialogResult.Yes Then

                    KoneksiDB()

                    Dim cmd As New MySqlCommand(
                    "DELETE FROM mahasiswa WHERE nim=@nim", conn
                )
                    cmd.Parameters.AddWithValue("@nim", nim)
                    cmd.ExecuteNonQuery()

                    conn.Close()

                    MessageBox.Show("Data berhasil dihapus.")
                    TampilData()
                End If

        End Select
    End Sub
    Private Sub refreshBtn_Click(
    sender As Object,
    e As EventArgs
) Handles refreshBtn.Click

        TampilData()

        MessageBox.Show("Data berhasil diperbarui!")

    End Sub

    Private Sub tambahBtn_Click(
    sender As Object,
    e As EventArgs
) Handles tambahBtn.Click

        Dim form As New createMahasiswa()
        form.ShowDialog()
        TampilData()

    End Sub
End Class
