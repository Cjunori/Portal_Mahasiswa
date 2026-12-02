<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dataMahasiswa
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
        Label1 = New Label()
        dgvMahasiswa = New DataGridView()
        refreshBtn = New Button()
        tambahBtn = New Button()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        Label1.Location = New Point(339, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(272, 54)
        Label1.TabIndex = 0
        Label1.Text = "MAHASISWA"
        ' 
        ' dgvMahasiswa
        ' 
        dgvMahasiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMahasiswa.Location = New Point(60, 125)
        dgvMahasiswa.Name = "dgvMahasiswa"
        dgvMahasiswa.RowHeadersWidth = 51
        dgvMahasiswa.Size = New Size(803, 333)
        dgvMahasiswa.TabIndex = 1
        ' 
        ' refreshBtn
        ' 
        refreshBtn.Location = New Point(503, 512)
        refreshBtn.Name = "refreshBtn"
        refreshBtn.Size = New Size(192, 65)
        refreshBtn.TabIndex = 2
        refreshBtn.Text = "Refresh"
        refreshBtn.UseVisualStyleBackColor = True
        ' 
        ' tambahBtn
        ' 
        tambahBtn.Location = New Point(222, 512)
        tambahBtn.Name = "tambahBtn"
        tambahBtn.Size = New Size(192, 65)
        tambahBtn.TabIndex = 3
        tambahBtn.Text = "Tambah"
        tambahBtn.UseVisualStyleBackColor = True
        ' 
        ' dataMahasiswa
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(960, 640)
        Controls.Add(tambahBtn)
        Controls.Add(refreshBtn)
        Controls.Add(dgvMahasiswa)
        Controls.Add(Label1)
        Name = "dataMahasiswa"
        Text = "Form1"
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents dgvMahasiswa As DataGridView
    Friend WithEvents refreshBtn As Button
    Friend WithEvents tambahBtn As Button

End Class
