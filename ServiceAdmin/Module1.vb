Imports System.Data.Odbc
Module Module1
    Public cnn As OdbcConnection
    Public cmd As OdbcCommand
    Public rs As OdbcDataReader, rs1 As OdbcDataReader, rs2 As OdbcDataReader, rs3 As OdbcDataReader
    Public adp As OdbcDataAdapter
    Public ds As New DataSet
    Public sql As String
    Public bandera As Boolean, bandera1 As Boolean, bandera2 As Boolean


    Public Function VALOR(ByVal value As Double) As String
        Select Case value
            Case 0 : VALOR = "CERO"
            Case 1 : VALOR = "UNA"
            Case 2 : VALOR = "DOS"
            Case 3 : VALOR = "TRES"
            Case 4 : VALOR = "CUATRO"
            Case 5 : VALOR = "CINCO"
            Case 6 : VALOR = "SEIS"
            Case 7 : VALOR = "SIETE"
            Case 8 : VALOR = "OCHO"
            Case 9 : VALOR = "NUEVE"
            Case 10 : VALOR = "DIEZ"
            Case 11 : VALOR = "ONCE"
            Case 12 : VALOR = "DOCE"
            Case 13 : VALOR = "TRECE"
            Case 14 : VALOR = "CATORCE"
            Case 15 : VALOR = "QUINCE"
            Case Is < 20 : VALOR = "DIECI" & VALOR(value - 10)
            Case 20 : VALOR = "VEINTE"
            Case Is < 30 : VALOR = "VEINTI" & VALOR(value - 20)
            Case 30 : VALOR = "TREINTA"
            Case 40 : VALOR = "CUARENTA"
            Case 50 : VALOR = "CINCUENTA"
            Case 60 : VALOR = "SESENTA"
            Case 70 : VALOR = "SETENTA"
            Case 80 : VALOR = "OCHENTA"
            Case 90 : VALOR = "NOVENTA"
            Case Is < 100 : VALOR = VALOR(Int(value \ 10) * 10) & " Y " & VALOR(value Mod 10)
            Case 100 : VALOR = "CIEN"
            Case Is < 200 : VALOR = "CIENTO " & VALOR(value - 100)
            Case 200, 300, 400, 600, 800 : VALOR = VALOR(Int(value \ 100)) & "CIENTOS"
            Case 500 : VALOR = "QUINIENTOS"
            Case 700 : VALOR = "SETECIENTOS"
            Case 900 : VALOR = "NOVECIENTOS"
            Case Is < 1000 : VALOR = VALOR(Int(value \ 100) * 100) & " " & VALOR(value Mod 100)
            Case 1000 : VALOR = "MIL"
            Case Is < 2000 : VALOR = "MIL " & VALOR(value Mod 1000)
            Case Is < 1000000 : VALOR = VALOR(Int(value \ 1000)) & " MIL"
                If value Mod 1000 Then VALOR = VALOR & " " & VALOR(value Mod 1000)
            Case 1000000 : VALOR = "UN MILLON"
            Case Is < 2000000 : VALOR = "UN MILLON " & VALOR(value Mod 1000000)
            Case Is < 1000000000000.0# : VALOR = VALOR(Int(value / 1000000)) & " MILLONES "
                If (value - Int(value / 1000000) * 1000000) Then VALOR = VALOR & " " & VALOR(value - Int(value / 1000000) * 1000000)
            Case 1000000000000.0# : VALOR = "UN BILLON"
            Case Is < 2000000000000.0# : VALOR = "UN BILLON " & VALOR(value - Int(value / 1000000000000.0#) * 1000000000000.0#)
            Case Else : VALOR = VALOR(Int(value / 1000000000000.0#)) & " BILLONES"
                If (value - Int(value / 1000000000000.0#) * 1000000000000.0#) Then VALOR = VALOR & " " & VALOR(value - Int(value / 1000000000000.0#) * 1000000000000.0#)
        End Select
    End Function

    Public Sub x()
        cmd = New OdbcCommand(sql, cnn) 'primer parametro es la variable donde esta la consulta, la segunda es en cnn'
        cmd.CommandType = CommandType.Text
        If bandera = False Then
            rs = cmd.ExecuteReader
            bandera = True
        Else
            If bandera1 = False Then
                rs1 = cmd.ExecuteReader
                bandera1 = True
            Else
                If bandera2 = False Then
                    rs2 = cmd.ExecuteReader
                    bandera2 = True
                Else
                    rs3 = cmd.ExecuteReader
                End If
            End If
        End If
        cmd.Dispose()
    End Sub

    Public Sub conexion()
        Try 'si no hay errores entra en el try, sino entra en el catch'
            cnn = New OdbcConnection("DSN=service") 'data source name-->nombre de la base dentro del odbc'
            cnn.Open()
        Catch ex As Exception
            MsgBox(ex.Message & vbCrLf & "ERROR DE CONEXION") 'el vbCrLf es un salto de linea'
            End
        End Try
    End Sub

    Public Sub grilla()
        adp = New OdbcDataAdapter(sql, cnn)
    End Sub

    
    
End Module
