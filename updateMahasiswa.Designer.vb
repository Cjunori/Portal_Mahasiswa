<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class updateMahasiswa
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
        createMahasiswaLabel = New Label()
        namaTxt = New TextBox()
        nimTxt = New TextBox()
        programStudiLabel = New Label()
        NamaLabel = New Label()
        nimLabel = New Label()
        kembaliBtn = New Button()
        simpanBtn = New Button()
        SuspendLayout()
        ' 
        ' prodiBox
        ' 
        prodiBox.FormattingEnabled = True
        prodiBox.Location = New Point(321, 279)
        prodiBox.Name = "prodiBox"
        prodiBox.Size = New Size(288, 28)
        prodiBox.TabIndex = 20
        ' 
        ' createMahasiswaLabel
        ' 
        createMahasiswaLabel.AutoSize = True
        createMahasiswaLabel.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        createMahasiswaLabel.Location = New Point(229, 38)
        createMahasiswaLabel.Name = "createMahasiswaLabel"
        createMahasiswaLabel.Size = New Size(380, 54)
        createMahasiswaLabel.TabIndex = 19
        createMahasiswaLabel.Text = "Update Mahasiswa"
        ' 
        ' namaTxt
        ' 
        namaTxt.Location = New Point(321, 212)
        namaTxt.Name = "namaTxt"
        namaTxt.Size = New Size(288, 27)
        namaTxt.TabIndex = 18
        ' 
        ' nimTxt
        ' 
        nimTxt.Location = New Point(321, 156)
        nimTxt.Name = "nimTxt"
        nimTxt.Size = New Size(288, 27)
        nimTxt.TabIndex = 17
        ' 
        ' programStudiLabel
        ' 
        programStudiLabel.AutoSize = True
        programStudiLabel.Location = New Point(191, 279)
        programStudiLabel.Name = "programStudiLabel"
        programStudiLabel.Size = New Size(104, 20)
        programStudiLabel.TabIndex = 16
        programStudiLabel.Text = "Program Studi"
        ' 
        ' NamaLabel
        ' 
        NamaLabel.AutoSize = True
        NamaLabel.Location = New Point(191, 217)
        NamaLabel.Name = "NamaLabel"
        NamaLabel.Size = New Size(49, 20)
        NamaLabel.TabIndex = 15
        NamaLabel.Text = "Nama"
        ' 
        ' nimLabel
        ' 
        nimLabel.AutoSize = True
        nimLabel.Location = New Point(191, 160)
        nimLabel.Name = "nimLabel"
        nimLabel.Size = New Size(37, 20)
        nimLabel.TabIndex = 14
        nimLabel.Text = "NIM"
        ' 
        ' kembaliBtn
        ' 
        kembaliBtn.Location = New Point(442, 357)
        kembaliBtn.Name = "kembaliBtn"
        kembaliBtn.Size = New Size(129, 52)
        kembaliBtn.TabIndex = 13
        kembaliBtn.Text = "Kembali"
        kembaliBtn.UseVisualStyleBackColor = True
        ' 
        ' simpanBtn
        ' 
        simpanBtn.Location = New Point(245, 357)
        simpanBtn.Name = "simpanBtn"
        simpanBtn.Size = New Size(129, 52)
        simpanBtn.TabIndex = 12
        simpanBtn.Text = "Simpan"
        simpanBtn.UseVisualStyleBackColor = True
        ' 
        ' updateMahasiswa
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(prodiBox)
        Controls.Add(createMahasiswaLabel)
        Controls.Add(namaTxt)
        Controls.Add(nimTxt)
        Controls.Add(programStudiLabel)
        Controls.Add(NamaLabel)
        Controls.Add(nimLabel)
        Controls.Add(kembaliBtn)
        Controls.Add(simpanBtn)
        Name = "updateMahasiswa"
        Text = "updateMahasiswa"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents prodiBox As ComboBox
    Friend WithEvents createMahasiswaLabel As Label
    Friend WithEvents namaTxt As TextBox
    Friend WithEvents nimTxt As TextBox
    Friend WithEvents programStudiLabel As Label
    Friend WithEvents NamaLabel As Label
    Friend WithEvents nimLabel As Label
    Friend WithEvents kembaliBtn As Button
    Friend WithEvents simpanBtn As Button
End Class
