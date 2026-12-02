Public Class viewMahasiswa

    Private Sub viewMahasiswa_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        nimTxt.ReadOnly = True
        namaTxt.ReadOnly = True
        prodiBox.Enabled = False

    End Sub

    Private Sub kembaliBtn_Click(
        sender As Object,
        e As EventArgs
    )

        Close()

    End Sub

End Class