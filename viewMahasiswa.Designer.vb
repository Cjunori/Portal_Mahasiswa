<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewMahasiswa
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        prodiBox = New ComboBox()
        viewMahasiswalabel = New Label()
        namaTxt = New TextBox()
        nimTxt = New TextBox()
        programStudiLabel = New Label()
        NamaLabel = New Label()
        nimLabel = New Label()
        SuspendLayout()
        ' 
        ' prodiBox
        ' 
        prodiBox.FormattingEnabled = True
        prodiBox.Location = New Point(412, 294)
        prodiBox.Name = "prodiBox"
        prodiBox.Size = New Size(288, 28)
        prodiBox.TabIndex = 29
        ' 
        ' viewMahasiswalabel
        ' 
        viewMahasiswalabel.AutoSize = True
        viewMahasiswalabel.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        viewMahasiswalabel.Location = New Point(262, 67)
        viewMahasiswalabel.Name = "viewMahasiswalabel"
        viewMahasiswalabel.Size = New Size(333, 54)
        viewMahasiswalabel.TabIndex = 28
        viewMahasiswalabel.Text = "View Mahasiswa"
        ' 
        ' namaTxt
        ' 
        namaTxt.Location = New Point(412, 227)
        namaTxt.Name = "namaTxt"
        namaTxt.Size = New Size(288, 27)
        namaTxt.TabIndex = 27
        ' 
        ' nimTxt
        ' 
        nimTxt.Location = New Point(412, 171)
        nimTxt.Name = "nimTxt"
        nimTxt.Size = New Size(288, 27)
        nimTxt.TabIndex = 26
        ' 
        ' programStudiLabel
        ' 
        programStudiLabel.AutoSize = True
        programStudiLabel.Location = New Point(175, 298)
        programStudiLabel.Name = "programStudiLabel"
        programStudiLabel.Size = New Size(104, 20)
        programStudiLabel.TabIndex = 25
        programStudiLabel.Text = "Program Studi"
        ' 
        ' NamaLabel
        ' 
        NamaLabel.AutoSize = True
        NamaLabel.Location = New Point(175, 236)
        NamaLabel.Name = "NamaLabel"
        NamaLabel.Size = New Size(49, 20)
        NamaLabel.TabIndex = 24
        NamaLabel.Text = "Nama"
        ' 
        ' nimLabel
        ' 
        nimLabel.AutoSize = True
        nimLabel.Location = New Point(175, 179)
        nimLabel.Name = "nimLabel"
        nimLabel.Size = New Size(37, 20)
        nimLabel.TabIndex = 23
        nimLabel.Text = "NIM"
        ' 
        ' viewMahasiswa
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(878, 543)
        Controls.Add(prodiBox)
        Controls.Add(viewMahasiswalabel)
        Controls.Add(namaTxt)
        Controls.Add(nimTxt)
        Controls.Add(programStudiLabel)
        Controls.Add(NamaLabel)
        Controls.Add(nimLabel)
        Name = "viewMahasiswa"
        Text = "viewMahasiswa"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents prodiBox As ComboBox
    Friend WithEvents viewMahasiswalabel As Label
    Friend WithEvents namaTxt As TextBox
    Friend WithEvents nimTxt As TextBox
    Friend WithEvents programStudiLabel As Label
    Friend WithEvents NamaLabel As Label
    Friend WithEvents nimLabel As Label
End Class
