Option Explicit On
Option Strict On

Imports SmartRestaurantPOS.Data
Imports SmartRestaurantPOS.Models

Namespace Logic
    Public Enum OrderState
        EmptyOrder
        ActiveOrder
        CheckedOut
    End Enum

    Public Class OrderEngine
        Public ReadOnly Property OrderLines As List(Of OrderLineItem)
        Public Property DiscountRate As Decimal = 0D
        Public Property CurrentState As OrderState = OrderState.EmptyOrder

        Public Sub AddItem(item As MenuItem, quantity As Integer, Optional notes As String = "")
            If item Is Nothing Then
                Throw New ArgumentNullException(NameOf(item))
            End If

            If quantity <= 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(quantity), "Quantity must be greater than zero.")
            End If

            'if app was just checked out, start fresh for the next order
            If CurrentState = OrderState.CheckedOut Then
                OrderLines.Clear()
                DiscountRate = 0D
            End If

            'Merge quantity if the same item is already in the order
            For Each existing As OrderLineItem In OrderLines
                If existing.Item IsNot Nothing AndAlso existing.Item.ItemId = item.ItemId Then
                    existing.Quantity += quantity
                    If Not String.IsNullOrWhiteSpace(notes) Then
                        existing.SpecialNotes = notes.Trim()
                    End If

                    CurrentState = OrderState.ActiveOrder
                    Return
                End If
            Next

            OrderLines.Add(New OrderLineItem(item, quantity, notes.Trim()))
            CurrentState = OrderState.ActiveOrder

        End Sub

        Public Sub RemoveAt(index As Integer)
            If index < 0 OrElse index >= OrderLines.Count Then
                Throw New ArgumentOutOfRangeException(NameOf(index), "Select an order item to remove.")
            End If

            OrderLines.RemoveAt(index)
            CurrentState = If(OrderLines.Count = 0, OrderState.EmptyOrder, OrderState.ActiveOrder)
        End Sub

        Public Sub ClearOrder()
            OrderLines.Clear()
            DiscountRate = 0D
            CurrentState = OrderState.EmptyOrder
        End Sub

        Public Sub MarkCheckedOut()
            If OrderLines.Count = 0 Then
                Throw New InvalidOperationException("Cannot check out an empty order.")
            End If
            CurrentState = OrderState.CheckedOut
        End Sub

        Public Function GetSubTotal() As Decimal
            Dim total As Decimal = 0D
            For Each line As OrderLineItem In OrderLines
                total += line.LineSubtotal()
            Next
            Return Decimal.Round(total, 2)
        End Function

        Public Function GetDiscountAmount() As Decimal
            Return Decimal.Round(GetSubTotal() * DiscountRate, 2)
        End Function

        Public Function GetTaxableAmount() As Decimal
            Dim taxable As Decimal = GetSubTotal() - GetDiscountAmount()
            Return If(taxable < 0D, 0D, taxable)

        End Function

        Public Function GetVatAmount() As Decimal
            Return Decimal.Round(GetTaxableAmount() * MenuRepository.VatRate, 2)
        End Function

        Public Function GetGrandTotal() As Decimal
            Return Decimal.Round(GetTaxableAmount() + GetVatAmount(), 2)
        End Function

        Public Function GetStatusMessage() As String
            Select Case CurrentState
                Case OrderState.EmptyOrder
                    Return "Ready - Add Menu items to start the order."
                Case OrderState.ActiveOrder
                    Return $"Order Active ({OrderLines.Count} item line(s))"
                Case OrderState.CheckedOut
                    Return "Order Checked Out - Receipt ready."
                Case Else
                    Return "Ready"
            End Select
        End Function
    End Class
End Namespace
