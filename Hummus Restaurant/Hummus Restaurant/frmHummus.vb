'Program:  Hummus Made to Order
'Author:   Corinne Hoisington
'Date:     November, 2022
'Purpose:  To calculate the cost of a hummus platters with a 
'           loyalty points program.
'
'Edits done by Andrew Stein, 11/29/2022, error in the decision structure, error in the math calculating discount, error in values in the radiobutton values

Option Strict On
Public Class frmHummus

    Private Sub btnCalculate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCalculate.Click
        'These events occur when the user clicks the calculate button.
        Dim decSandwichCost As Decimal
        Dim decFinal As Decimal
        Dim cdblDiscount As Double = 0.05
        Dim decDiscount As Decimal
        Dim strOrder As String = ""
        Dim intPoints As Integer
        Dim strPoints As String
        Dim strNumSandwiches As String
        Dim intNumSandwiches As Integer
        Dim decSubTotal As Decimal

        strNumSandwiches = txtNumSandwiches.Text
        strPoints = txtPoints.Text

        If IsNumeric(strNumSandwiches) AndAlso Convert.ToInt32(strNumSandwiches) > 0 Then
            intNumSandwiches = Convert.ToInt32(strNumSandwiches)

            If radTurkey.Checked Then
                'This number was 11.97 not 11.79
                decSandwichCost = 11.79D
                strOrder = "Turkey"
            ElseIf radFalafel.Checked Then
                decSandwichCost = 10.99D
                strOrder = "Falafel"
            ElseIf radBab.Checked Then
                decSandwichCost = 12.99D
                strOrder = "Babganush"
            ElseIf radChicken.Checked Then
                decSandwichCost = 9.99D
                strOrder = "Chicken"
            ElseIf radMushroom.Checked Then
                decSandwichCost = 6.99D
                strOrder = "Mushroom"
            End If

            decSubTotal = Convert.ToDecimal(intNumSandwiches * decSandwichCost)
            lblSubTotal.Text = decSubTotal.ToString("C")

            'I changed the decision from asking if not equal to null to asking if it is numeric so it does the same thing and more without using not
            If IsNumeric(strPoints) AndAlso Convert.ToInt32(strPoints) > 0 Then
                intPoints = Convert.ToInt32(strPoints)



                'This was the previous line "decDiscount = Convert.ToDecimal(intPoints - (cdblDiscount / 100))"
                '------------------------------------
                Dim dbltotaldiscountpercentage As Double
                dbltotaldiscountpercentage = ((intPoints \ 10) * cdblDiscount)

                decDiscount = Convert.ToDecimal(decSubTotal * dbltotaldiscountpercentage)
                '-------------------------------------


                lblDiscount.Text = decDiscount.ToString("C")
            End If

            decFinal = decSubTotal - decDiscount

            lblFinalCost.Text = decFinal.ToString("C")
            

        Else
            MsgBox("Please enter a number of sandwiches.", , "Input Error")

            txtNumSandwiches.Focus()
            radTurkey.Checked = True
            radFalafel.Checked = False
            radBab.Checked = False
            radChicken.Checked = False
            radMushroom.Checked = False

        End If

    End Sub

    Private Sub frmHummus_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        txtNumSandwiches.Focus()
        txtPoints.Text = ""
        lblSubTotal.Text = "$000.00"
        lblDiscount.Text = "$000.00"
        lblFinalCost.Text = "$000.00"
        radTurkey.Checked = True
        radFalafel.Checked = False
        radBab.Checked = False
        radChicken.Checked = False
        radMushroom.Checked = False


    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtNumSandwiches.Text = ""
        txtNumSandwiches.Focus()
        txtPoints.Text = ""
        lblSubTotal.Text = "$000.00"
        lblDiscount.Text = "$000.00"
        lblFinalCost.Text = "$000.00"
        radTurkey.Checked = True
        radFalafel.Checked = False
        radBab.Checked = False
        radChicken.Checked = False
        radMushroom.Checked = False


    End Sub


End Class

'Platter desired: Roasted Turkey at $11.79
'Number of Platters: 1
'Number of Loyalty Points: 15
'Subtotal(1 platter at $11.79) = $11.79
'Discount for loyalty points (5.0% of $11.79) = $0.59
'Total of the Order = $11.20

'Platter desired: Falafel at $10.99
'Number of Platters: 4
'Number of Loyalty Points: 143
'Subtotal(1 platter at $11.79) = $43.96
'Discount for loyalty points (70.0% of $43.96) = 30.78
'Total of the Order = $13.18

'Platter desired: Babaganush at $12.99
'Number of Platters: 3
'Number of Loyalty Points: 20
'Subtotal(1 platter at $11.79) = $38.97
'Discount for loyalty points (10.0% of $38.97) = $3.90
'Total of the Order = $35.07

'Platter desired: Chicken at $9.99
'Number of Platters: 2
'Number of Loyalty Points: 0
'Subtotal(1 platter at $11.79) = $19.98
'Discount for loyalty points (0.0% of $19.98) = 0
'Total of the Order = $19.98