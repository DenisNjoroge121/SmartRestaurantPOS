Option Explicit On
Option Strict On
Namespace Models
    Public Class OrderLineItem
        Public Property Item As MenuItem
        Public Property Quantity As Integer
        Public Property SpecialNotes As String

        Public ReadOnly Property LineSubtotal As Decimal
            Get
                If Item Is Nothing OrElse Quantity <= 0 Then
                    Return 0D
                End If
                Return Item.UnitPrice * Quantity
            End Get
        End Property

        Public Sub New()
            Item = Nothing
            Quantity = 1
            SpecialNotes = String.Empty
        End Sub

        Public Sub New(item As MenuItem, quantity As Integer, specialNotes As String)
            Me.Item = item
            Me.Quantity = quantity
            Me.SpecialNotes = specialNotes
        End Sub

        Public Overrides Function ToString() As String
            Dim itemLabel As String = If(Item IsNot Nothing, Item.ItemName, "Unknown Item")
            Return $"OrderLineItem: {itemLabel} x {Quantity} - Subtotal: ${LineSubtotal:N2}"
        End Function
    End Class
End Namespace

