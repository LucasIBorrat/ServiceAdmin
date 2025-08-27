Public Class AgregarService

    Private Sub btnCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCliente.Click
        Me.Hide()
        Cliente.Show()

    End Sub

    Private Sub AgregarService_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call conexion()
    End Sub
End Class