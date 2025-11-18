<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        txtImporte = New TextBox()
        Label1 = New Label()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        Panel2 = New Panel()
        LBLsaldo = New Label()
        Label2 = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Panel1.Controls.Add(txtImporte)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(135, 99)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(502, 247)
        Panel1.TabIndex = 0
        ' 
        ' txtImporte
        ' 
        txtImporte.Location = New Point(171, 89)
        txtImporte.Name = "txtImporte"
        txtImporte.Size = New Size(166, 23)
        txtImporte.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label1.Location = New Point(198, 61)
        Label1.Name = "Label1"
        Label1.Size = New Size(101, 25)
        Label1.TabIndex = 0
        Label1.Text = "Importe $"
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Button1.Location = New Point(674, 385)
        Button1.Name = "Button1"
        Button1.Size = New Size(114, 53)
        Button1.TabIndex = 1
        Button1.Text = "Salir"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Button2.Location = New Point(306, 352)
        Button2.Name = "Button2"
        Button2.Size = New Size(166, 53)
        Button2.TabIndex = 2
        Button2.Text = "Cerrar Cuenta"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Button3.Location = New Point(658, 146)
        Button3.Name = "Button3"
        Button3.Size = New Size(114, 53)
        Button3.TabIndex = 3
        Button3.Text = "Deposito"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Button4.Location = New Point(658, 219)
        Button4.Name = "Button4"
        Button4.Size = New Size(114, 53)
        Button4.TabIndex = 4
        Button4.Text = "Extraccion"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Panel2.Controls.Add(LBLsaldo)
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(135, 24)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(502, 69)
        Panel2.TabIndex = 1
        ' 
        ' LBLsaldo
        ' 
        LBLsaldo.AutoSize = True
        LBLsaldo.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        LBLsaldo.Location = New Point(258, 30)
        LBLsaldo.Name = "LBLsaldo"
        LBLsaldo.Size = New Size(0, 25)
        LBLsaldo.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label2.Location = New Point(180, 30)
        Label2.Name = "Label2"
        Label2.Size = New Size(78, 25)
        Label2.TabIndex = 0
        Label2.Text = "Saldo $"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        ClientSize = New Size(800, 450)
        Controls.Add(Panel2)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Panel1)
        Name = "Form2"
        Text = "Form2"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents txtImporte As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents LBLsaldo As Label
    Friend WithEvents Label2 As Label
End Class
