<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHummus
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblMade = New System.Windows.Forms.Label()
        Me.lblFinalCost = New System.Windows.Forms.Label()
        Me.radBab = New System.Windows.Forms.RadioButton()
        Me.radMushroom = New System.Windows.Forms.RadioButton()
        Me.radChicken = New System.Windows.Forms.RadioButton()
        Me.pnlCarType = New System.Windows.Forms.Panel()
        Me.radFalafel = New System.Windows.Forms.RadioButton()
        Me.radTurkey = New System.Windows.Forms.RadioButton()
        Me.lblPayment = New System.Windows.Forms.Label()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.picCar = New System.Windows.Forms.PictureBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtNumSandwiches = New System.Windows.Forms.TextBox()
        Me.txtPoints = New System.Windows.Forms.TextBox()
        Me.pnlCarType.SuspendLayout()
        CType(Me.picCar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblMade
        '
        Me.lblMade.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMade.Location = New System.Drawing.Point(166, 115)
        Me.lblMade.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblMade.Name = "lblMade"
        Me.lblMade.Size = New System.Drawing.Size(179, 31)
        Me.lblMade.TabIndex = 49
        Me.lblMade.Text = "Made-to-Order"
        '
        'lblFinalCost
        '
        Me.lblFinalCost.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFinalCost.Location = New System.Drawing.Point(655, 614)
        Me.lblFinalCost.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblFinalCost.Name = "lblFinalCost"
        Me.lblFinalCost.Size = New System.Drawing.Size(141, 36)
        Me.lblFinalCost.TabIndex = 46
        Me.lblFinalCost.Text = "$000.00"
        '
        'radBab
        '
        Me.radBab.Font = New System.Drawing.Font("Courier New", 10.0!)
        Me.radBab.Location = New System.Drawing.Point(19, 118)
        Me.radBab.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.radBab.Name = "radBab"
        Me.radBab.Size = New System.Drawing.Size(279, 31)
        Me.radBab.TabIndex = 2
        Me.radBab.Text = "Babaganush $12.99"
        '
        'radMushroom
        '
        Me.radMushroom.Font = New System.Drawing.Font("Courier New", 10.0!)
        Me.radMushroom.Location = New System.Drawing.Point(19, 211)
        Me.radMushroom.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.radMushroom.Name = "radMushroom"
        Me.radMushroom.Size = New System.Drawing.Size(253, 31)
        Me.radMushroom.TabIndex = 4
        Me.radMushroom.Text = "Mushroom $6.99"
        '
        'radChicken
        '
        Me.radChicken.Font = New System.Drawing.Font("Courier New", 10.0!)
        Me.radChicken.Location = New System.Drawing.Point(19, 165)
        Me.radChicken.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.radChicken.Name = "radChicken"
        Me.radChicken.Size = New System.Drawing.Size(253, 31)
        Me.radChicken.TabIndex = 3
        Me.radChicken.Text = "Chicken  $9.99"
        '
        'pnlCarType
        '
        Me.pnlCarType.BackColor = System.Drawing.Color.OldLace
        Me.pnlCarType.Controls.Add(Me.radMushroom)
        Me.pnlCarType.Controls.Add(Me.radChicken)
        Me.pnlCarType.Controls.Add(Me.radBab)
        Me.pnlCarType.Controls.Add(Me.radFalafel)
        Me.pnlCarType.Controls.Add(Me.radTurkey)
        Me.pnlCarType.Location = New System.Drawing.Point(52, 173)
        Me.pnlCarType.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlCarType.Name = "pnlCarType"
        Me.pnlCarType.Size = New System.Drawing.Size(350, 271)
        Me.pnlCarType.TabIndex = 48
        '
        'radFalafel
        '
        Me.radFalafel.Font = New System.Drawing.Font("Courier New", 10.0!)
        Me.radFalafel.Location = New System.Drawing.Point(19, 69)
        Me.radFalafel.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.radFalafel.Name = "radFalafel"
        Me.radFalafel.Size = New System.Drawing.Size(279, 31)
        Me.radFalafel.TabIndex = 1
        Me.radFalafel.Text = "Falafel $10.99"
        '
        'radTurkey
        '
        Me.radTurkey.Font = New System.Drawing.Font("Courier New", 10.0!)
        Me.radTurkey.Location = New System.Drawing.Point(19, 22)
        Me.radTurkey.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.radTurkey.Name = "radTurkey"
        Me.radTurkey.Size = New System.Drawing.Size(299, 31)
        Me.radTurkey.TabIndex = 0
        Me.radTurkey.Text = "Roasted Turkey $11.79"
        '
        'lblPayment
        '
        Me.lblPayment.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPayment.Location = New System.Drawing.Point(478, 614)
        Me.lblPayment.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPayment.Name = "lblPayment"
        Me.lblPayment.Size = New System.Drawing.Size(171, 31)
        Me.lblPayment.TabIndex = 47
        Me.lblPayment.Text = "Please Pay:"
        '
        'btnCalculate
        '
        Me.btnCalculate.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculate.Location = New System.Drawing.Point(483, 420)
        Me.btnCalculate.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(138, 41)
        Me.btnCalculate.TabIndex = 44
        Me.btnCalculate.Text = "Calculate"
        '
        'btnClear
        '
        Me.btnClear.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.Location = New System.Drawing.Point(659, 419)
        Me.btnClear.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(138, 42)
        Me.btnClear.TabIndex = 45
        Me.btnClear.Text = "Clear"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Garamond", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(91, 52)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(330, 46)
        Me.lblTitle.TabIndex = 51
        Me.lblTitle.Text = "Hummus Platters"
        '
        'picCar
        '
        Me.picCar.Image = Global.Hummus_Restaurant.My.Resources.Resources.hummus
        Me.picCar.Location = New System.Drawing.Point(468, 56)
        Me.picCar.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.picCar.Name = "picCar"
        Me.picCar.Size = New System.Drawing.Size(298, 309)
        Me.picCar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picCar.TabIndex = 50
        Me.picCar.TabStop = False
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(478, 488)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(171, 31)
        Me.Label4.TabIndex = 56
        Me.Label4.Text = "Sub Total:"
        '
        'lblSubTotal
        '
        Me.lblSubTotal.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubTotal.Location = New System.Drawing.Point(655, 485)
        Me.lblSubTotal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(141, 36)
        Me.lblSubTotal.TabIndex = 57
        Me.lblSubTotal.Text = "$000.00"
        '
        'lblDiscount
        '
        Me.lblDiscount.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDiscount.Location = New System.Drawing.Point(655, 548)
        Me.lblDiscount.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(141, 45)
        Me.lblDiscount.TabIndex = 58
        Me.lblDiscount.Text = "$000.00"
        '
        'Label5
        '
        Me.Label5.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(478, 550)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(171, 31)
        Me.Label5.TabIndex = 59
        Me.Label5.Text = "Discount:"
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(105, 488)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(223, 31)
        Me.Label1.TabIndex = 60
        Me.Label1.Text = "Number Platters:"
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Franklin Gothic Book", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(105, 548)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(171, 39)
        Me.Label6.TabIndex = 61
        Me.Label6.Text = "Loyalty Points:"
        '
        'txtNumSandwiches
        '
        Me.txtNumSandwiches.Location = New System.Drawing.Point(335, 485)
        Me.txtNumSandwiches.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtNumSandwiches.Name = "txtNumSandwiches"
        Me.txtNumSandwiches.Size = New System.Drawing.Size(66, 26)
        Me.txtNumSandwiches.TabIndex = 62
        '
        'txtPoints
        '
        Me.txtPoints.Location = New System.Drawing.Point(335, 548)
        Me.txtPoints.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPoints.Name = "txtPoints"
        Me.txtPoints.Size = New System.Drawing.Size(66, 26)
        Me.txtPoints.TabIndex = 63
        '
        'frmHummus
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PaleGoldenrod
        Me.ClientSize = New System.Drawing.Size(843, 729)
        Me.Controls.Add(Me.txtPoints)
        Me.Controls.Add(Me.txtNumSandwiches)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lblDiscount)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblMade)
        Me.Controls.Add(Me.lblFinalCost)
        Me.Controls.Add(Me.pnlCarType)
        Me.Controls.Add(Me.lblPayment)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.picCar)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmHummus"
        Me.Text = "Hummus Platters Made-to-Order"
        Me.pnlCarType.ResumeLayout(False)
        CType(Me.picCar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblMade As System.Windows.Forms.Label
    Friend WithEvents lblFinalCost As System.Windows.Forms.Label
    Friend WithEvents radBab As System.Windows.Forms.RadioButton
    Friend WithEvents radMushroom As System.Windows.Forms.RadioButton
    Friend WithEvents radChicken As System.Windows.Forms.RadioButton
    Friend WithEvents pnlCarType As System.Windows.Forms.Panel
    Friend WithEvents radFalafel As System.Windows.Forms.RadioButton
    Friend WithEvents radTurkey As System.Windows.Forms.RadioButton
    Friend WithEvents lblPayment As System.Windows.Forms.Label
    Friend WithEvents btnCalculate As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents picCar As System.Windows.Forms.PictureBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents lblSubTotal As System.Windows.Forms.Label
    Friend WithEvents lblDiscount As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtNumSandwiches As System.Windows.Forms.TextBox
    Friend WithEvents txtPoints As System.Windows.Forms.TextBox

End Class
