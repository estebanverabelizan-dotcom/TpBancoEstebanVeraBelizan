Public Class Form2
    Private cuenta As Cuenta
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cuenta = New Cuenta(0)
        ActualizarSaldo()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        cuenta.Depositar(Val(txtImporte.Text))
        ActualizarSaldo()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If cuenta.Extraer(txtImporte.Text) = False Then
            MsgBox("Extracción rechazada. Límite diario de $50000 superado.")
        Else
            MsgBox("Extracción realizada con éxito.")
        End If
        ActualizarSaldo()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        cuenta.Extraer()
        ActualizarSaldo()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Application.Exit()
    End Sub
    Private Sub ActualizarSaldo()
        LBLsaldo.Text = cuenta.Saldo.ToString() & " $"
    End Sub
End Class