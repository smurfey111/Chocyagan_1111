Public Class Form1
    Dim prices As Decimal() = {120, 150, 160, 130, 170}

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbBeverage.Items.Add("Espresso")
        cmbBeverage.Items.Add("Latte")
        cmbBeverage.Items.Add("Cappuccino")
        cmbBeverage.Items.Add("Americano")
        cmbBeverage.Items.Add("Mocha")
        cmbBeverage.SelectedIndex = 0
    End Sub
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim name As String = txtName.Text()
        If name = "" Then
            MessageBox.Show("Please enter your name.")
            Return
        End If

        Dim beverageIndex As Integer = cmbBeverage.SelectedIndex
        Dim quantity As Integer = numQuantity.Value
        If quantity <= 0 Then
            MessageBox.Show("Please enter a valid quantity.")
            Return
        End If

        Dim subtotal As Decimal = prices(beverageIndex) * quantity

        Dim discount As Decimal = 0
        If chkLoyaltyDiscount.Checked Then
            discount = subtotal * 0.1
        End If

        Dim total As Decimal = subtotal - discount
        lblSubtotal.Text = "Subtotal: P" & subtotal.ToString("F2")
        lblDiscount.Text = "Discount: P" & discount.ToString("F2")
        lblTotal.Text = "Total: P" & total.ToString("F2")

    End Sub
End Class
