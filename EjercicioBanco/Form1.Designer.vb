<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Button1 = New Button()
        Button2 = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Desc = New Label()
        Label5 = New Label()
        Label6 = New Label()
        txtNombre = New TextBox()
        txtApellido = New TextBox()
        txtDireccion = New TextBox()
        txtDescubierto = New TextBox()
        txtTelefono = New TextBox()
        txtDNI = New TextBox()
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Button1.Location = New Point(634, 392)
        Button1.Name = "Button1"
        Button1.Size = New Size(154, 46)
        Button1.TabIndex = 0
        Button1.Text = "Salir"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Button2.Location = New Point(329, 346)
        Button2.Name = "Button2"
        Button2.Size = New Size(154, 46)
        Button2.TabIndex = 1
        Button2.Text = "Alta Cliente"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label1.Location = New Point(81, 185)
        Label1.Name = "Label1"
        Label1.Size = New Size(86, 25)
        Label1.TabIndex = 2
        Label1.Text = "Nombre"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label2.Location = New Point(81, 237)
        Label2.Name = "Label2"
        Label2.Size = New Size(86, 25)
        Label2.TabIndex = 3
        Label2.Text = "Apellido"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label3.Location = New Point(71, 287)
        Label3.Name = "Label3"
        Label3.Size = New Size(96, 25)
        Label3.TabIndex = 4
        Label3.Text = "Direccion"
        ' 
        ' Desc
        ' 
        Desc.AutoSize = True
        Desc.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Desc.Location = New Point(394, 287)
        Desc.Name = "Desc"
        Desc.Size = New Size(136, 25)
        Desc.TabIndex = 7
        Desc.Text = "Descubierto $"
        Desc.Visible = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label5.Location = New Point(441, 237)
        Label5.Name = "Label5"
        Label5.Size = New Size(89, 25)
        Label5.TabIndex = 6
        Label5.Text = "Telefono"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label6.Location = New Point(483, 185)
        Label6.Name = "Label6"
        Label6.Size = New Size(47, 25)
        Label6.TabIndex = 5
        Label6.Text = "DNI"
        ' 
        ' txtNombre
        ' 
        txtNombre.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        txtNombre.Location = New Point(173, 185)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(190, 33)
        txtNombre.TabIndex = 8
        ' 
        ' txtApellido
        ' 
        txtApellido.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        txtApellido.Location = New Point(173, 234)
        txtApellido.Name = "txtApellido"
        txtApellido.Size = New Size(190, 33)
        txtApellido.TabIndex = 9
        ' 
        ' txtDireccion
        ' 
        txtDireccion.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        txtDireccion.Location = New Point(173, 284)
        txtDireccion.Name = "txtDireccion"
        txtDireccion.Size = New Size(190, 33)
        txtDireccion.TabIndex = 10
        ' 
        ' txtDescubierto
        ' 
        txtDescubierto.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        txtDescubierto.Location = New Point(536, 284)
        txtDescubierto.Name = "txtDescubierto"
        txtDescubierto.Size = New Size(190, 33)
        txtDescubierto.TabIndex = 13
        txtDescubierto.Visible = False
        ' 
        ' txtTelefono
        ' 
        txtTelefono.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        txtTelefono.Location = New Point(536, 234)
        txtTelefono.Name = "txtTelefono"
        txtTelefono.Size = New Size(190, 33)
        txtTelefono.TabIndex = 12
        ' 
        ' txtDNI
        ' 
        txtDNI.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        txtDNI.Location = New Point(536, 185)
        txtDNI.Name = "txtDNI"
        txtDNI.Size = New Size(190, 33)
        txtDNI.TabIndex = 11
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        RadioButton1.Location = New Point(173, 71)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(136, 29)
        RadioButton1.TabIndex = 14
        RadioButton1.TabStop = True
        RadioButton1.Text = "Caja Ahorro"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        RadioButton2.Location = New Point(536, 71)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(182, 29)
        RadioButton2.TabIndex = 15
        RadioButton2.TabStop = True
        RadioButton2.Text = "Cuenta Corrinete"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        ClientSize = New Size(800, 450)
        Controls.Add(RadioButton2)
        Controls.Add(RadioButton1)
        Controls.Add(txtDescubierto)
        Controls.Add(txtTelefono)
        Controls.Add(txtDNI)
        Controls.Add(txtDireccion)
        Controls.Add(txtApellido)
        Controls.Add(txtNombre)
        Controls.Add(Desc)
        Controls.Add(Label5)
        Controls.Add(Label6)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Desc As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtApellido As TextBox
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents txtDescubierto As TextBox
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents txtDNI As TextBox
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton

End Class
