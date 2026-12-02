<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class createMahasiswa
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        simpanBtn = New Button()
        kembaliBtn = New Button()
        nimLabel = New Label()
        NamaLabel = New Label()
        programStudiLabel = New Label()
        nimTxt = New TextBox()
        namaTxt = New TextBox()
        createMahasiswaLabel = New Label()
        prodiBox = New ComboBox()
        SuspendLayout()
        ' 
        ' simpanBtn
        ' 
        simpanBtn.Location = New Point(223, 334)
        simpanBtn.Name = "simpanBtn"
        simpanBtn.Size = New Size(129, 52)
        simpanBtn.TabIndex = 0
        simpanBtn.Text = "Simpan"
        simpanBtn.UseVisualStyleBackColor = True
        ' 
        ' kembaliBtn
        ' 
        kembaliBtn.Location = New Point(406, 334)
        kembaliBtn.Name = "kembaliBtn"
        kembaliBtn.Size = New Size(129, 52)
        kembaliBtn.TabIndex = 2
        kembaliBtn.Text = "Kembali"
        kembaliBtn.UseVisualStyleBackColor = True
        ' 
        ' nimLabel
        ' 
        nimLabel.AutoSize = True
        nimLabel.Location = New Point(151, 116)
        nimLabel.Name = "nimLabel"
        nimLabel.Size = New Size(37, 20)
        nimLabel.TabIndex = 4
        nimLabel.Text = "NIM"
        ' 
        ' NamaLabel
        ' 
        NamaLabel.AutoSize = True
        NamaLabel.Location = New Point(151, 173)
        NamaLabel.Name = "NamaLabel"
        NamaLabel.Size = New Size(49, 20)
        NamaLabel.TabIndex = 5
        NamaLabel.Text = "Nama"
        ' 
        ' programStudiLabel
        ' 
        programStudiLabel.AutoSize = True
        programStudiLabel.Location = New Point(151, 235)
        programStudiLabel.Name = "programStudiLabel"
        programStudiLabel.Size = New Size(104, 20)
        programStudiLabel.TabIndex = 6
        programStudiLabel.Text = "Program Studi"
        ' 
        ' nimTxt
        ' 
        nimTxt.Location = New Point(281, 112)
        nimTxt.Name = "nimTxt"
        nimTxt.Size = New Size(288, 27)
        nimTxt.TabIndex = 7
        ' 
        ' namaTxt
        ' 
        namaTxt.Location = New Point(281, 168)
        namaTxt.Name = "namaTxt"
        namaTxt.Size = New Size(288, 27)
        namaTxt.TabIndex = 8
        ' 
        ' createMahasiswaLabel
        ' 
        createMahasiswaLabel.AutoSize = True
        createMahasiswaLabel.Location = New Point(152, 52)
        createMahasiswaLabel.Name = "createMahasiswaLabel"
        createMahasiswaLabel.Size = New Size(128, 20)
        createMahasiswaLabel.TabIndex = 10
        createMahasiswaLabel.Text = "Create Mahasiswa"
        ' 
        ' prodiBox
        ' 
        prodiBox.FormattingEnabled = True
        prodiBox.Location = New Point(281, 235)
        prodiBox.Name = "prodiBox"
        prodiBox.Size = New Size(288, 28)
        prodiBox.TabIndex = 11
        ' 
        ' createMahasiswa
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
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
        Name = "createMahasiswa"
        Text = "Mahasiswa"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Friend WithEvents simpanBtn As Button
    Friend WithEvents kembaliBtn As Button
    Friend WithEvents nimLabel As Label
    Friend WithEvents NamaLabel As Label
    Friend WithEvents programStudiLabel As Label
    Friend WithEvents nimTxt As TextBox
    Friend WithEvents namaTxt As TextBox
    Friend WithEvents createMahasiswaLabel As Label
    Friend WithEvents prodiBox As ComboBox
End Class
