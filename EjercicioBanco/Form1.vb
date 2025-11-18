Imports System.IO

Public Class Form1
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        txtDescubierto.Visible = False
        Desc.Visible = False
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        txtDescubierto.Visible = True
        Desc.Visible = True
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim cli As New Cliente()

        cli.nombre = txtNombre.Text
        cli.apellido = txtApellido.Text
        cli.DNI = Val(txtDNI.Text)
        cli.telefono_celular = Val(txtTelefono.Text)
        cli.descubierto = Val(Desc.Text)
        cli.direccion = txtDireccion.Text

        If RadioButton1.Checked Then
            cli.TipoCuenta = "A"c
        ElseIf RadioButton2.Checked Then
            cli.TipoCuenta = "C"c
        End If

        MsgBox(cli.Datos(), vbInformation, "Banco1")

        If txtDireccion.Text = "" Or txtNombre.Text = "" Or txtApellido.Text = "" Or txtDNI.Text = "" Or txtTelefono.Text = "" Then
            MsgBox("Faltan ingresar datos", vbCritical)
        Else
            Form2.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        End
    End Sub
End Class