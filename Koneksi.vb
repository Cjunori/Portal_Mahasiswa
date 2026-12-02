Imports MySqlConnector

Module koneksi
    Public conn As MySqlConnection
    Public Sub KoneksiDB()
        conn = New MySqlConnection(
                "server=localhost;
             user id=root;
             password=;
             database=yii2"
            )

        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If

    End Sub
End Module