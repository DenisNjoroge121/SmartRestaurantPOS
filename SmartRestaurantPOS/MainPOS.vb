Option Strict On
Option Explicit On

Imports SmartRestaurantPOS.Data
Imports SmartRestaurantPOS.Models
Imports SmartRestaurantPOS.Logic

Public Class MainPOS
    ' Create a private instance of our order processing logic
    Private ReadOnly _orderEngine As New OrderEngine()

    ' Maintain local lists of catalog items for category filtering
    Private _allMenuItems As List(Of MenuItem) = New List(Of MenuItem)()

    ''' <summary>
    ''' Form Load Event: Runs once on application start to initialize dropdowns, 
    ''' menus, and bind our mock menu data.
    ''' </summary>
    Private Sub frmMainPOS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' 1. Start the live clock timer
            tmrClock.Interval = 1000
            tmrClock.Enabled = True
            UpdateClock()

            ' 2. Populate the Categories filter dropdown
            cmbCategory.Items.Clear()
            cmbCategory.Items.Add("All Categories")

            ' Fetch hardcoded catalog
            _allMenuItems = MenuRepository.GetSampleMenu()

            ' Extract distinct categories for our dropdown filter
            For Each item In _allMenuItems
                If Not cmbCategory.Items.Contains(item.Category) Then
                    cmbCategory.Items.Add(item.Category)
                End If
            Next
            cmbCategory.SelectedIndex = 0 ' Defaults to "All Categories"

            ' 3. Populate our Discount ComboBox from memory dictionary
            cmbDiscount.Items.Clear()
            For Each discountName In MenuRepository.GetDiscountRates().Keys
                cmbDiscount.Items.Add(discountName)
            Next
            cmbDiscount.SelectedIndex = 0 ' Default: None (0%)

            ' 4. Bind / Show available products
            RefreshCatalogList()

            ' 5. Clear / Reset current transaction display
            UpdateOrderDisplay()

        Catch ex As Exception
            MessageBox.Show($"An error occurred during initialization: {ex.Message}",
                            "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Category Selection Changed: Filters the list of items based on chosen category.
    ''' </summary>
    Private Sub cmbCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategory.SelectedIndexChanged
        RefreshCatalogList()
    End Sub

    ''' <summary>
    ''' Populates and filters the available menu items list based on Selected Category.
    ''' </summary>
    Private Sub RefreshCatalogList()
        lstMenuItems.Items.Clear()
        Dim selectedCategory As String = cmbCategory.SelectedItem.ToString()

        For Each item In _allMenuItems
            If selectedCategory = "All Categories" OrElse item.Category = selectedCategory Then
                lstMenuItems.Items.Add(item)
            End If
        Next
    End Sub

    ''' <summary>
    ''' Button Add Click Event: validates selected inputs and appends them to the running Order.
    ''' </summary>
    Private Sub btnAddItem_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
        ' Clear previous input highlights
        errProvider.Clear()

        Dim selectedItem As MenuItem = TryCast(lstMenuItems.SelectedItem, MenuItem)
        Dim quantity As Integer = CInt(nudQuantity.Value)
        Dim specialNotes As String = txtNotes.Text.Trim()

        ' Exception and Input Validation checks (No-Crash Rule)
        If selectedItem Is Nothing Then
            errProvider.SetError(lstMenuItems, "Please select an item from the menu catalog.")
            MessageBox.Show("Please select an item from the menu catalog first.",
                            "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If quantity <= 0 OrElse quantity > 100 Then
            errProvider.SetError(nudQuantity, "Quantity must be between 1 and 100.")
            Return
        End If

        Try
            ' Send values to logical state engine
            _orderEngine.AddItem(selectedItem, quantity, specialNotes)

            ' UI Refresh
            UpdateOrderDisplay()

            ' Reset entry controls for next prompt
            nudQuantity.Value = 1
            txtNotes.Clear()
            lstMenuItems.ClearSelected()

        Catch ex As Exception
            MessageBox.Show($"Could not add item to list: {ex.Message}", "Processing Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' Button Remove Selected Click Event: Deletes an added row from our memory array list.
    ''' </summary>
    Private Sub btnRemoveItem_Click(sender As Object, e As EventArgs) Handles btnRemoveItem.Click
        errProvider.Clear()
        Dim selectedIndex As Integer = lstOrderLines.SelectedIndex

        If selectedIndex < 0 Then
            MessageBox.Show("Please highlight an active item in your order view to remove.",
                            "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            _orderEngine.RemoveAt(selectedIndex)
            UpdateOrderDisplay()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Discount Value Changed: Re-runs calculation totals as discount choices toggle.
    ''' </summary>
    Private Sub cmbDiscount_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbDiscount.SelectedIndexChanged
        If cmbDiscount.SelectedItem IsNot Nothing Then
            Dim selectedKey As String = cmbDiscount.SelectedItem.ToString()
            Dim rates As Dictionary(Of String, Decimal) = MenuRepository.GetDiscountRates()

            If rates.ContainsKey(selectedKey) Then
                _orderEngine.DiscountRate = rates(selectedKey)
                UpdateOrderDisplay()
            End If
        End If
    End Sub

    ''' <summary>
    ''' Button Clear Order Event: Resets core state variables back to initial IDLE/Empty state.
    ''' </summary>
    Private Sub btnClearOrder_Click(sender As Object, e As EventArgs) Handles btnClearOrder.Click
        If MessageBox.Show("Are you sure you want to discard this active order?",
                           "Cancel Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            _orderEngine.ClearOrder()
            cmbDiscount.SelectedIndex = 0
            UpdateOrderDisplay()
        End If
    End Sub

    ''' <summary>
    ''' Live Clock Tick: Updates timestamp strip at 1-second intervals based on local computer system clock.
    ''' </summary>
    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        UpdateClock()
    End Sub

    Private Sub UpdateClock()
        ' Updates the timer visual strip - fits Nairobi, Kenya Time zone criteria based on local machine time
        lblClock.Text = DateTime.Now.ToString("dd-MMM-yyyy  HH:mm:ss")
    End Sub

    ''' <summary>
    ''' Live Calculations & Data Grid Binder: recalculates line values, updating active forms labels.
    ''' </summary>
    Private Sub UpdateOrderDisplay()
        ' 1. Re-bind Order History 
        lstOrderLines.Items.Clear()
        For Each line In _orderEngine.OrderLines
            lstOrderLines.Items.Add(line)
        Next

        ' 2. Formulating total label updates
        Dim subtotal As Decimal = _orderEngine.GetSubTotal()
        Dim discountAmt As Decimal = _orderEngine.GetDiscountAmount()
        Dim vatAmt As Decimal = _orderEngine.GetVatAmount()
        Dim grandTotal As Decimal = _orderEngine.GetGrandTotal()

        lblSubtotalValue.Text = $"KES {subtotal:N2}"
        lblDiscountValue.Text = $"- KES {discountAmt:N2}"
        lblVatValue.Text = $"KES {vatAmt:N2}"
        lblGrandTotalValue.Text = $"KES {grandTotal:N2}"

        ' 3. Dynamic Footer/Status Message Refresh
        lblStatus.Text = _orderEngine.GetStatusMessage()

        ' Enable / Disable UI Actions dynamically based on order item count
        Dim hasItems As Boolean = _orderEngine.OrderLines.Count > 0
        btnCheckout.Enabled = hasItems
        btnRemoveItem.Enabled = hasItems
        btnClearOrder.Enabled = hasItems
    End Sub

    ''' <summary>
    ''' Checkout button Click Event: Generates receipt confirmation and commits / finalizes sale transaction.
    ''' </summary>
    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        Try
            If _orderEngine.OrderLines.Count = 0 Then
                MessageBox.Show("Cannot complete sale on an empty shopping order.",
                                "Required Action", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return
            End If

            ' Create order-specific values like "Dine In" / "Takeaway" based on UI selection
            Dim orderType As String = If(rbDineIn.Checked, "Dine In", "Takeaway")

            ' Formulate itemized check-out Receipt text for dynamic report outputs and receipts window popup
            Dim receiptText As New System.Text.StringBuilder()
            receiptText.AppendLine("      KENYATTA UNIVERSITY CAFETERIA")
            receiptText.AppendLine("       * event-driven POS system *")
            receiptText.AppendLine(New String("-"c, 44))
            receiptText.AppendLine($"Date-Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
            receiptText.AppendLine($"Order Type: {orderType}")
            receiptText.AppendLine(New String("-"c, 44))
            receiptText.AppendLine(String.Format("{0,-18}{1,6}{2,10}{3,10}", "Item", "Qty", "Price", "Subtotal"))
            receiptText.AppendLine(New String("-"c, 44))

            For Each line In _orderEngine.OrderLines
                Dim nameTruncated As String = If(line.Item.ItemName.Length > 16,
                                                 line.Item.ItemName.Substring(0, 16),
                                                 line.Item.ItemName)
                receiptText.AppendLine(String.Format("{0,-18}{1,6}{2,10:N2}{3,10:N2}",
                                                     nameTruncated,
                                                     line.Quantity,
                                                     line.Item.UnitPrice,
                                                     line.LineSubtotal))
                If Not String.IsNullOrEmpty(line.SpecialNotes) Then
                    receiptText.AppendLine($"  *Notes: {line.SpecialNotes}")
                End If
            Next

            receiptText.AppendLine(New String("-"c, 44))
            receiptText.AppendLine(String.Format("{0,-24}{1,20:N2}", "Subtotal:", _orderEngine.GetSubTotal()))
            receiptText.AppendLine(String.Format("{0,-24}{1,20:N2}", "Discount Offered:", -_orderEngine.GetDiscountAmount()))
            receiptText.AppendLine(String.Format("{0,-24}{1,20:N2}", "VAT (16%):", _orderEngine.GetVatAmount()))
            receiptText.AppendLine(New String("="c, 44))
            receiptText.AppendLine(String.Format("TOTAL AMOUNT:           KES {0,16:N2}", _orderEngine.GetGrandTotal()))
            receiptText.AppendLine(New String("="c, 44))
            receiptText.AppendLine("    Thank you for choosing us! Welcome back.")

            ' Display invoice details in receipt dialogue dialog box
            MessageBox.Show(receiptText.ToString(), "Order Completed & Receipt Generated",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Finalize & Transition state back to Empty for the next user transaction
            _orderEngine.MarkCheckedOut()
            _orderEngine.ClearOrder()
            cmbDiscount.SelectedIndex = 0
            UpdateOrderDisplay()

        Catch ex As Exception
            MessageBox.Show($"Check-Out processing failed: {ex.Message}", "Fatal Processing Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub
End Class