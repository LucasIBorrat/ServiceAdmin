<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AgregarService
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
        Me.btnCliente = New System.Windows.Forms.Button()
        Me.txtCliente = New System.Windows.Forms.TextBox()
        Me.txtProd = New System.Windows.Forms.TextBox()
        Me.chbRevisado = New System.Windows.Forms.CheckBox()
        Me.chbEntregado = New System.Windows.Forms.CheckBox()
        Me.chbReparado = New System.Windows.Forms.CheckBox()
        Me.txtMod = New System.Windows.Forms.TextBox()
        Me.lblDescripFalla = New System.Windows.Forms.Label()
        Me.lblDescrip = New System.Windows.Forms.Label()
        Me.lblModelo = New System.Windows.Forms.Label()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblCliente = New System.Windows.Forms.Label()
        Me.lblRepuesto = New System.Windows.Forms.Label()
        Me.lblCostoRep = New System.Windows.Forms.Label()
        Me.txtCostoRepuesto = New System.Windows.Forms.TextBox()
        Me.txtRepuesto = New System.Windows.Forms.TextBox()
        Me.txtDescripFalla = New System.Windows.Forms.TextBox()
        Me.txtDescrip = New System.Windows.Forms.TextBox()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.btnAgregar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnCliente
        '
        Me.btnCliente.Location = New System.Drawing.Point(29, 36)
        Me.btnCliente.Name = "btnCliente"
        Me.btnCliente.Size = New System.Drawing.Size(156, 47)
        Me.btnCliente.TabIndex = 0
        Me.btnCliente.Text = "SELECCIONAR CLIENTE"
        Me.btnCliente.UseVisualStyleBackColor = True
        '
        'txtCliente
        '
        Me.txtCliente.Location = New System.Drawing.Point(261, 50)
        Me.txtCliente.Name = "txtCliente"
        Me.txtCliente.Size = New System.Drawing.Size(187, 20)
        Me.txtCliente.TabIndex = 1
        '
        'txtProd
        '
        Me.txtProd.Location = New System.Drawing.Point(224, 174)
        Me.txtProd.Name = "txtProd"
        Me.txtProd.Size = New System.Drawing.Size(187, 20)
        Me.txtProd.TabIndex = 3
        '
        'chbRevisado
        '
        Me.chbRevisado.AutoSize = True
        Me.chbRevisado.Location = New System.Drawing.Point(29, 512)
        Me.chbRevisado.Name = "chbRevisado"
        Me.chbRevisado.Size = New System.Drawing.Size(77, 17)
        Me.chbRevisado.TabIndex = 5
        Me.chbRevisado.Text = "Revisado?"
        Me.chbRevisado.UseVisualStyleBackColor = True
        '
        'chbEntregado
        '
        Me.chbEntregado.AutoSize = True
        Me.chbEntregado.Location = New System.Drawing.Point(242, 512)
        Me.chbEntregado.Name = "chbEntregado"
        Me.chbEntregado.Size = New System.Drawing.Size(81, 17)
        Me.chbEntregado.TabIndex = 6
        Me.chbEntregado.Text = "Entregado?"
        Me.chbEntregado.UseVisualStyleBackColor = True
        '
        'chbReparado
        '
        Me.chbReparado.AutoSize = True
        Me.chbReparado.Location = New System.Drawing.Point(136, 512)
        Me.chbReparado.Name = "chbReparado"
        Me.chbReparado.Size = New System.Drawing.Size(79, 17)
        Me.chbReparado.TabIndex = 7
        Me.chbReparado.Text = "Reparado?"
        Me.chbReparado.UseVisualStyleBackColor = True
        '
        'txtMod
        '
        Me.txtMod.Location = New System.Drawing.Point(224, 215)
        Me.txtMod.Name = "txtMod"
        Me.txtMod.Size = New System.Drawing.Size(187, 20)
        Me.txtMod.TabIndex = 8
        '
        'lblDescripFalla
        '
        Me.lblDescripFalla.AutoSize = True
        Me.lblDescripFalla.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescripFalla.Location = New System.Drawing.Point(26, 334)
        Me.lblDescripFalla.Name = "lblDescripFalla"
        Me.lblDescripFalla.Size = New System.Drawing.Size(142, 18)
        Me.lblDescripFalla.TabIndex = 10
        Me.lblDescripFalla.Text = "Descrip. de falla"
        '
        'lblDescrip
        '
        Me.lblDescrip.AutoSize = True
        Me.lblDescrip.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescrip.Location = New System.Drawing.Point(26, 245)
        Me.lblDescrip.Name = "lblDescrip"
        Me.lblDescrip.Size = New System.Drawing.Size(101, 18)
        Me.lblDescrip.TabIndex = 11
        Me.lblDescrip.Text = "Descripcion"
        '
        'lblModelo
        '
        Me.lblModelo.AutoSize = True
        Me.lblModelo.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblModelo.Location = New System.Drawing.Point(26, 214)
        Me.lblModelo.Name = "lblModelo"
        Me.lblModelo.Size = New System.Drawing.Size(66, 18)
        Me.lblModelo.TabIndex = 12
        Me.lblModelo.Text = "Modelo"
        '
        'lblFecha
        '
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFecha.Location = New System.Drawing.Point(26, 117)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(55, 18)
        Me.lblFecha.TabIndex = 13
        Me.lblFecha.Text = "Fecha"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(26, 176)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(174, 18)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "Nombre de Producto"
        '
        'lblCliente
        '
        Me.lblCliente.AutoSize = True
        Me.lblCliente.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCliente.Location = New System.Drawing.Point(323, 29)
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Size = New System.Drawing.Size(66, 18)
        Me.lblCliente.TabIndex = 15
        Me.lblCliente.Text = "Cliente"
        '
        'lblRepuesto
        '
        Me.lblRepuesto.AutoSize = True
        Me.lblRepuesto.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRepuesto.Location = New System.Drawing.Point(26, 433)
        Me.lblRepuesto.Name = "lblRepuesto"
        Me.lblRepuesto.Size = New System.Drawing.Size(85, 18)
        Me.lblRepuesto.TabIndex = 19
        Me.lblRepuesto.Text = "Repuesto"
        '
        'lblCostoRep
        '
        Me.lblCostoRep.AutoSize = True
        Me.lblCostoRep.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCostoRep.Location = New System.Drawing.Point(26, 472)
        Me.lblCostoRep.Name = "lblCostoRep"
        Me.lblCostoRep.Size = New System.Drawing.Size(164, 18)
        Me.lblCostoRep.TabIndex = 18
        Me.lblCostoRep.Text = "Costo de Repuesto"
        '
        'txtCostoRepuesto
        '
        Me.txtCostoRepuesto.Location = New System.Drawing.Point(224, 473)
        Me.txtCostoRepuesto.Name = "txtCostoRepuesto"
        Me.txtCostoRepuesto.Size = New System.Drawing.Size(187, 20)
        Me.txtCostoRepuesto.TabIndex = 17
        '
        'txtRepuesto
        '
        Me.txtRepuesto.Location = New System.Drawing.Point(224, 434)
        Me.txtRepuesto.Name = "txtRepuesto"
        Me.txtRepuesto.Size = New System.Drawing.Size(187, 20)
        Me.txtRepuesto.TabIndex = 16
        '
        'txtDescripFalla
        '
        Me.txtDescripFalla.Location = New System.Drawing.Point(29, 355)
        Me.txtDescripFalla.Multiline = True
        Me.txtDescripFalla.Name = "txtDescripFalla"
        Me.txtDescripFalla.Size = New System.Drawing.Size(360, 65)
        Me.txtDescripFalla.TabIndex = 36
        '
        'txtDescrip
        '
        Me.txtDescrip.Location = New System.Drawing.Point(29, 266)
        Me.txtDescrip.Multiline = True
        Me.txtDescrip.Name = "txtDescrip"
        Me.txtDescrip.Size = New System.Drawing.Size(360, 65)
        Me.txtDescrip.TabIndex = 37
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Location = New System.Drawing.Point(123, 115)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(200, 20)
        Me.DateTimePicker1.TabIndex = 38
        '
        'btnAgregar
        '
        Me.btnAgregar.Location = New System.Drawing.Point(372, 537)
        Me.btnAgregar.Name = "btnAgregar"
        Me.btnAgregar.Size = New System.Drawing.Size(156, 47)
        Me.btnAgregar.TabIndex = 39
        Me.btnAgregar.Text = "AGREGAR SERVICE"
        Me.btnAgregar.UseVisualStyleBackColor = True
        '
        'AgregarService
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(540, 595)
        Me.Controls.Add(Me.btnAgregar)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.txtDescrip)
        Me.Controls.Add(Me.txtDescripFalla)
        Me.Controls.Add(Me.lblRepuesto)
        Me.Controls.Add(Me.lblCostoRep)
        Me.Controls.Add(Me.txtCostoRepuesto)
        Me.Controls.Add(Me.txtRepuesto)
        Me.Controls.Add(Me.lblCliente)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblFecha)
        Me.Controls.Add(Me.lblModelo)
        Me.Controls.Add(Me.lblDescrip)
        Me.Controls.Add(Me.lblDescripFalla)
        Me.Controls.Add(Me.txtMod)
        Me.Controls.Add(Me.chbReparado)
        Me.Controls.Add(Me.chbEntregado)
        Me.Controls.Add(Me.chbRevisado)
        Me.Controls.Add(Me.txtProd)
        Me.Controls.Add(Me.txtCliente)
        Me.Controls.Add(Me.btnCliente)
        Me.Name = "AgregarService"
        Me.Text = "Agregar Service"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnCliente As System.Windows.Forms.Button
    Friend WithEvents txtCliente As System.Windows.Forms.TextBox
    Friend WithEvents txtProd As System.Windows.Forms.TextBox
    Friend WithEvents chbRevisado As System.Windows.Forms.CheckBox
    Friend WithEvents chbEntregado As System.Windows.Forms.CheckBox
    Friend WithEvents chbReparado As System.Windows.Forms.CheckBox
    Friend WithEvents txtMod As System.Windows.Forms.TextBox
    Friend WithEvents lblDescripFalla As System.Windows.Forms.Label
    Friend WithEvents lblDescrip As System.Windows.Forms.Label
    Friend WithEvents lblModelo As System.Windows.Forms.Label
    Friend WithEvents lblFecha As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents lblCliente As System.Windows.Forms.Label
    Friend WithEvents lblRepuesto As System.Windows.Forms.Label
    Friend WithEvents lblCostoRep As System.Windows.Forms.Label
    Friend WithEvents txtCostoRepuesto As System.Windows.Forms.TextBox
    Friend WithEvents txtRepuesto As System.Windows.Forms.TextBox
    Friend WithEvents txtDescripFalla As System.Windows.Forms.TextBox
    Friend WithEvents txtDescrip As System.Windows.Forms.TextBox
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnAgregar As System.Windows.Forms.Button
End Class
