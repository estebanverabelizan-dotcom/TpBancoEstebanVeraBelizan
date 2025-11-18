Public Class Cuenta

    Private _saldo As Decimal
    Private totalRetiradoHoy As Decimal = 0
    Private fechaUltimoRetiro As Date = Date.Today
    Private Const LimiteDiario As Decimal = 50000
    Public Property Saldo As Decimal
        Get
            Return _saldo
        End Get
        Set(value As Decimal)
            _saldo = value
        End Set
    End Property
    Public Sub New(saldoInicial As Decimal)
        _saldo = saldoInicial
    End Sub
    Public Sub Depositar(monto As Decimal)
        If monto > 0 Then
            _saldo += monto
        Else
            MsgBox("El importe a depositar debe ser mayor a 0", vbCritical)
        End If
    End Sub

    Public Function Extraer(monto As Decimal) As Boolean

        If monto <= 0 Then
            MsgBox("El importe debe ser mayor a 0", vbCritical)
            Return False
        End If

        If fechaUltimoRetiro <> Date.Today Then
            totalRetiradoHoy = 0
            fechaUltimoRetiro = Date.Today
        End If

        If totalRetiradoHoy + monto > LimiteDiario Then
            Return False
        End If

        _saldo -= monto
        totalRetiradoHoy += monto

        Return True
    End Function

    Public Sub Extraer()
        If _saldo >= 0 Then
            MsgBox("Cuenta cerrada exitosamente", vbInformation)
            _saldo = 0
        Else
            MsgBox("Imposible cerrar la cuenta porque tiene saldo deudor", vbCritical)
        End If
    End Sub
End Class

